import re

file_path = r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivCity.cs'
with open(file_path, 'r', encoding='utf-8') as f:
    code = f.read()

code = re.sub(r'Debug\.Log\(\$"\<color=green\>\[D.*? L.*?nh T.*?t\]\</color\> D.*? d.*? th.*?nh c.*?ng \{unitPrefab\.name\} t.*?i t.*?a d.*? Hex: \{spawnTilePos\}"\);', 
              r'Debug.Log($"<color=green>[Đẻ Lính Tốt]</color> Đã đẻ thành công {unitPrefab.name} tại tọa độ Hex: {spawnTilePos}");', code)

with open(file_path, 'w', encoding='utf-8-sig') as f:
    f.write(code)

print('Fixed CivCity.cs')
