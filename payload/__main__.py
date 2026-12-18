"""Offline rebuild. Only the temporary working directory receives output."""
import ctypes as ct,os,sys,hashlib,json,zipfile,subprocess as sp,concurrent.futures as cf
from pathlib import Path
sys.stdout.reconfigure(encoding='utf8',errors='replace',line_buffering=True)
def sha(b):return hashlib.sha256(b).hexdigest()
def norm(b):return b.replace(b'\r\n',b'\n')
def require(test,msg):
 if not test:raise RuntimeError(msg)
def args(line):
 split=ct.windll.shell32.CommandLineToArgvW
 split.argtypes=[ct.c_wchar_p,ct.POINTER(ct.c_int)]
 split.restype=ct.POINTER(ct.c_wchar_p)
 n=ct.c_int()
 ptr=split(line.strip(),ct.byref(n))
 try:return list(ptr[:n.value])
 finally:ct.windll.kernel32.LocalFree(ct.cast(ptr,ct.c_void_p))
def run(cmd,cwd,env,step):
 p=sp.run(cmd,cwd=cwd,env=env,stdout=sp.PIPE,stderr=sp.STDOUT)
 text=p.stdout.decode('utf8','replace')
 if p.returncode:
  errors=[l for l in text.splitlines() if 'error:' in l.lower()]
  raise RuntimeError(step+' failed. '+('\n'.join(errors[:4]) or text[-900:]))
 return text
def main():
 root=Path(sys.argv[1])
 tmp=Path.cwd()
 port=root/'godfather-recomp'
 build=port/'build-install'
 env=os.environ.copy()
 env['PYTHONDONTWRITEBYTECODE']='1'
 env['TEMP']=env['TMP']=str(tmp)
 env['PYTHONPATH']=str(root/'ps3recomp/tools')
 z=zipfile.ZipFile(sys.argv[0])
 print('Checking the European release and Reborn source files...')
 elf=root/"Godfather, The - The Don's Edition (Europe)/PS3_GAME/USRDIR/EBOOT.elf"
 require(elf.exists() and sha(elf.read_bytes())=='0edb8c7b5742e111a4d73e854f53098f0e90426823f082a4cec230815418b1af','Expected the original European BLES00043 v1.01 EBOOT.elf linked by Reborn Setup.')
 ls=[root/'.installer/work/ls'/('ls_'+n+'.bin') for n in ['0D1C0','0F9D4']]
 require(all(p.is_file() for p in ls),'Missing audio inputs in .installer/work/ls. Finish Reborn Setup first.')
 profiles=['patch.json','main.json']
 for name in profiles:
  changes=json.loads(z.read(name))
  if all((root/rel).is_file() and sha(norm((root/rel).read_bytes()))==v[0] for rel,v in changes.items()):
   break
 else:
  raise RuntimeError('Unsupported source revision or local source edits. See the compatibility table before updating Reborn.')
 print('Source profile: '+('b232dcb' if name=='patch.json' else '6d4ccca'))
 for rel,(before,after,ops) in changes.items():
  f=root/rel
  a=norm(f.read_bytes())
  require(sha(a)==before,'Source changed during setup: '+rel)
  lines=a.decode('utf8').splitlines(True)
  for i,j,s in reversed(ops):lines[i:j]=[s]
  data=''.join(lines).encode()
  require(sha(data)==after,'Source reconstruction failed for '+rel)
  (tmp/f.name).write_bytes(data)
 print('Preparing Xbox prompts for armed and unarmed controls...')
 glyph=port/'assets/gf_kbm_glyphs.bin'
 data=glyph.read_bytes()
 if sha(data)=='953bfa60891df30087ed69eddfbb2ad0f61382e21637089d12d58aaf02ff0252':
  data=Path(str(glyph)+'.before-xbox').read_bytes()
 require(sha(data)=='9378ff1fb44a3b6ce7d84bdb882fd9688a67c4b80f01c0784cd5cea3d5cdae56','Unknown Xbox prompt atlas. Restore the original glyph file first.')
 sys.path.insert(0,str(port/'tools'))
 from gf_xbox import build_xbox
 local=tmp/glyph.name
 local.write_bytes(data)
 build_xbox(local,str(Path(os.environ['WINDIR'])/'Fonts/arialbd.ttf'))
 require(sha(local.read_bytes())=='953bfa60891df30087ed69eddfbb2ad0f61382e21637089d12d58aaf02ff0252','Xbox prompt check failed. The installed font or image tools differ from the tested setup.')
 program=(build/'GodfatherRecomp.exe').read_bytes()
 require(program[:2]==b'MZ' and all(marker in program for marker in (b'GF_POST_AO',b'GF_FOOTIK',b'gf_kbm_glyphs.bin',b'SHADOW_HI_UNITS')) and b'[Local patch]' not in program,'Unrecognized or previously patched program. Restore your original standard executable first.')
 del program
 cache={}
 for l in (build/'CMakeCache.txt').read_text('utf8').splitlines():
  if ':' in l and '=' in l:cache[l.split(':')[0]]=l.split('=',1)[1]
 require(Path(cache['CMAKE_HOME_DIRECTORY'])==port,'The build cache points to a different installation. Rebuild with Reborn Setup in the selected folder.')
 ninja,clang,linker=[Path(cache[k]) for k in ['CMAKE_MAKE_PROGRAM','CMAKE_C_COMPILER','CMAKE_LINKER']]
 require(all(p.is_file() for p in (ninja,clang,linker)) and [p.name.lower() for p in (ninja,clang,linker)]==['ninja.exe','clang-cl.exe','lld-link.exe'],'Missing Ninja or Visual Studio LLVM tools. Repair the Reborn toolchain.')
 vc=next((p/'Auxiliary/Build/vcvars64.bat' for p in clang.parents if (p/'Auxiliary/Build/vcvars64.bat').is_file()),None)
 require(vc,'Cannot locate Visual Studio vcvars64.bat beside the cached compiler.')
 env['GFVCVARS']=str(vc)
 cmd=Path(os.environ['SystemRoot'])/'System32/cmd.exe'
 vs=run('"'+str(cmd)+'" /d /v:off /s /c ""%GFVCVARS%" >nul && set"',tmp,env,'Visual Studio environment')
 for l in vs.splitlines():
  if '=' in l and not l.startswith('='):
   k,v=l.split('=',1)
   if k.upper() in ('LIB','PATH','INCLUDE','LIBPATH','WINDOWSSDKDIR','VCTOOLSINSTALLDIR','UCRTVERSION','WINDOWSSDKVERSION'):env[k.upper()]=v
 lines=run([ninja,'-t','commands','GodfatherRecomp.exe'],build,env,'Reading Ninja commands').splitlines()
 link=args(lines[-1].split(' -- ')[-1].split(' &&')[0])
 require(Path(link[0]).name.lower()=='lld-link.exe','Unexpected linker command.')
 link=[x for x in link[1:] if not x.lower().startswith(('/out:','/implib:','/pdb:'))]
 tasks=[]
 for name in 'spu_recomp.c cellPad.c cellAudio.c gf_footik.c gf_prompts.c rsx_ui_overlay.c rsx_d3d12_backend.c main.cpp gf_coop_worldre.c gf_coop_combat.c spu_channels.c'.split():
  matching=[l for l in lines if 'clang-cl.exe' in l and l.rstrip('"').endswith('\\'+name) and (name!='spu_recomp.c' or 'gfmix' in l)]
  require(matching,'Missing compile command for '+name)
  line=matching[0]
  require(' -clang:-MD' in line,'Unexpected compiler flags for '+name)
  a=args(line)
  obj=next(v[3:] for v in a if v.startswith('/Fo'))
  dest=str(tmp/(name+'.obj'))
  jobs=[clang]+args(line.split(' -clang:-MD')[0])[1:]+['-I'+str(Path(a[-1]).parent),'/Fo'+dest,'-c','--',str(tmp/name)]
  tasks.append((name,jobs))
  if obj in link:link[link.index(obj)]=dest
  else:link.insert(1,dest)
 for obj in link:
  if obj.endswith('.obj') and not Path(obj).is_absolute():
   require((build/obj).is_file(),'Missing compiled objects. Finish the standard Reborn build first.')
 print('Regenerating the combat audio mixer from local files...')
 run([sys.executable,'-B',tmp/'gf_mix_plug_lift.py',*ls,elf,tmp],tmp,env,'Audio mixer generation')
 require(sha(norm((tmp/'spu_recomp.c').read_bytes()))==z.read('mixer.sha').decode(),'Mixer output differs from the tested EU build.')
 def compile(task):
  name,job=task
  run(job,build,env,'Compiling '+name)
  print('Compiled '+name)
 with cf.ThreadPoolExecutor(max_workers=3) as pool:list(pool.map(compile,tasks))
 print('Linking and verifying the patched program...')
 exe=tmp/'GodfatherRecomp.exe'
 run([linker]+link+['/out:'+str(exe),'/manifest:embed',"/manifestuac:level='asInvoker'",'/incremental:no','/implib:'+str(tmp/'local.lib'),'/pdb:'+str(tmp/'local.pdb')],build,env,'Linking')
 data=exe.read_bytes()
 for marker in (b'GF_MIX_HI',b'Xbox gun',b'GFXBOX01',b'GF_NEUTRAL',b'GF_POLYGON_OFFSET',b'GF_SHADOW_FIX',b'keep LB + RB held after grabbing',b'gf_quad('):
  require(marker in data,'Missing patch marker '+marker.decode())
 require(not any(b in data for b in (b'[v4test]',b'[blast]',b'V4_TMP',b'GF_STREET')),'Unexpected development build.')
 print('Verified the executable and both Xbox prompt layouts.')
if __name__=='__main__':
 try:main()
 except Exception as e:
  print('Build stopped. '+str(e))
  sys.exit(1)
