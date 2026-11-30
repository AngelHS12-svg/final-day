from pathlib import Path
from PIL import Image
import csv, json, shutil

ROOT=Path(__file__).resolve().parents[1]
QA=ROOT/'Docs/QA'
local=QA/'Instalacion-local'
summaries=[]
for label in ('1024x768','1920x1080','2560x1080','Resistencia-720p'):
    result=json.loads((local/label/'resultado.json').read_text(encoding='utf-8-sig'))
    guard=json.loads((local/label/'resumen.json').read_text(encoding='utf-8-sig'))
    assert result['version']=='1.0.0' and result['result']=='Passed'
    assert guard['original_profile_unchanged'] and guard['payload_unchanged'] and guard['player_exit_code']==0
    summaries.append({'prueba':label,'resolucion_real':f"{result['width']}x{result['height']}",'comprobaciones':guard['checks'],'ciclos':result['cycles'],'segundos_jugados':result['gameplaySeconds'],'fps_medios':result['averageFps'],'resultado':'Passed'})
    if label=='Resistencia-720p': endurance=result
assert endurance['gameplaySeconds']>=300 and endurance['averageFps']>=30
record=QA/'Recorrido-Player'
record.mkdir(exist_ok=True)
for name in ('resultado.json','resumen.json','Player.log'):
    shutil.copy2(local/'Resistencia-720p'/name,record/name)
old=QA/'Rendimiento.csv'
historical=QA/'Rendimiento-rc1-historico.csv'
if not historical.exists() and old.exists(): shutil.copy2(old,historical)
rows={'version':'1.0.0','sistema':endurance['system'],'cpu':endurance['cpu'],'gpu':endurance['gpu'],'ram_equipo_mb':endurance['ramMb'],'resolucion':f"{endurance['width']}x{endurance['height']}",'cuadros_jugando':endurance['sampledFrames'],'tiempo_jugando_segundos':endurance['gameplaySeconds'],'fps_promedio':endurance['averageFps'],'tiempo_cuadro_p95_ms':endurance['p95Milliseconds'],'tiempo_cuadro_p99_ms':endurance['p99Milliseconds'],'pico_memoria_unity_mb':endurance['peakUnityMb'],'ciclos':endurance['cycles'],'alcance':'Instalacion limpia en el mismo equipo. Recorridos automaticos con enemigos activos. Limite de 60 FPS. Sin beta humana externa ni otro hardware.'}
with old.open('w',encoding='utf-8-sig',newline='') as f:
    w=csv.writer(f);w.writerow(['metrica','valor']);w.writerows(rows.items())
(local/'resumen-global.json').write_text(json.dumps(summaries,ensure_ascii=False,indent=2),encoding='utf-8')
discarded=[]
for image in local.rglob('*.png'):
    with Image.open(image) as source:
        black=all(high==0 for low,high in source.convert('RGB').getextrema())
    if black:
        discarded.append(str(image.relative_to(local)))
        image.unlink()
(local/'metodo-capturas.json').write_text(json.dumps({'capturas_negras_excluidas':discarded,'interfaz':'Inspeccion estatica separada en Docs/QA/Interfaz-resoluciones. Capturas negras de ventana sin foco no se usan como evidencia visual.','rendimiento':'Tiempos del bucle de Unity bajo limite de 60 FPS; no son tiempos GPU ni FPS maximos. Prueba local, no otro hardware.'},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(summaries,ensure_ascii=False))
