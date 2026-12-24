import re

file_path = r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivUnit.cs'
with open(file_path, 'r', encoding='utf-8') as f:
    code = f.read()

code = re.sub(r'Debug\.Log\(\$"\<color=cyan\>\[D.*? ch\?\]\</color\> \{name\} phe \{factionId\} v.*?a c.*?m c.*?c d.*?ng th.*?nh ph.*? m.*?i!"\);', 
              r'Debug.Log($"<color=cyan>[Di cư]</color> {name} phe {factionId} vừa cắm cọc dựng thành phố mới!");', code)

with open(file_path, 'w', encoding='utf-8-sig') as f:
    f.write(code)

print('Fixed CivUnit.cs')
