import re

with open('D:/UnityProjects/MiniCiv/Assets/Scripts/Core/CivUnit.cs', 'r', encoding='utf-8') as f:
    content = f.read()

# Fix 1: Add HasStateAuthority check for MP deduction and Rpc_TakeDamage in AttackSequence
content = content.replace('currentMP -= 1;', 'if (HasStateAuthority) currentMP -= 1;')

pattern = r'(if\s*\(enemy\s*!=\s*null\s*&&\s*enemy\.Object\s*!=\s*null\)\s*\{\s*enemy\.Rpc_TakeDamage)'
replacement = r'if (HasStateAuthority && enemy != null && enemy.Object != null)\n            {\n                enemy.Rpc_TakeDamage'
content = re.sub(pattern, replacement, content)

with open('D:/UnityProjects/MiniCiv/Assets/Scripts/Core/CivUnit.cs', 'w', encoding='utf-8') as f:
    f.write(content)
print('CivUnit.cs updated')
