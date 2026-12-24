import re
file_path = r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivUnit.cs'
with open(file_path, 'r', encoding='utf-8-sig') as f:
    code = f.read()

# Fix the mojibake in AttackSequence
code = code.replace('// Tr 1 MP khi chAcm', '// Trừ 1 MP khi chém')
code = code.replace('// Xoay mt v? phA-a k `<ch', '// Xoay mặt về phía kẻ địch')
code = code.replace('// Thuy?n ccng phi xoay mt v? `A-ch', '// Thuyền cũng phải xoay mặt về đích')
code = code.replace('// KA-ch hot Animation', '// Kích hoạt Animation')
code = code.replace('// PhAt Am thanh Cannon/Gm vung', '// Phát âm thanh Cannon/Gươm vung')
code = code.replace('// ?i 0.5s cho kh>p v>i nh<p gm vung xu`ng', '// Đợi 0.5s cho khớp với nhịp gươm vung xuống')
code = code.replace('// Kim tra xem `A-ch cAn s`ng khA\'ng tr>c khi tr mAu', '// Kiểm tra xem địch còn sống không trước khi trừ máu')
code = code.replace('Debug.Log($"<color=red>[Bo lc]</color> {name} va chAcm {enemy.name} mt {combatStrength} HP!");', 'Debug.Log($"<color=red>[Bạo lực]</color> {name} vừa chém {enemy.name} mất {combatStrength} HP!");')

with open(file_path, 'w', encoding='utf-8-sig') as f:
    f.write(code)
print('Fixed AttackSequence mojibake')
