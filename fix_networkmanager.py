import re

file_path = r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\MiniCiv_NetworkManager.cs'
with open(file_path, 'r', encoding='utf-8') as f:
    code = f.read()

# Replace all Debug.Log inside MiniCiv_NetworkManager.cs using regex
code = re.sub(r'Debug\.Log\(\$"\<color=cyan\>\[Network\]\</color\> .*? ph.*?ng: \{roomName\}\.\.\."\);', 
              r'Debug.Log($"<color=cyan>[Network]</color> Đang kết nối vào phòng: {roomName}...");', code)

code = re.sub(r'Debug\.Log\("\<color=green\>\[Network \- Th.*?nh c.*?ng\]\</color\> .*? v.*?o ph.*?ng th.*?nh c.*?ng!"\);', 
              r'Debug.Log("<color=green>[Network - Thành công]</color> Đã vào phòng thành công!");', code)

code = re.sub(r'Debug\.LogError\(\$"\<color=red\>\[Network \- Th.*?t b.*?i\]\</color\> L.*?i k.*?t n.*?i: \{result\.ShutdownReason\} \| Chi ti.*?t: \{errMsg\}"\);', 
              r'Debug.LogError($"<color=red>[Network - Thất bại]</color> Lỗi kết nối: {result.ShutdownReason} | Chi tiết: {errMsg}");', code)

code = re.sub(r'Debug\.LogError\(\$"\<color=orange\>\[G.*?i .*? Fix\]\</color\> L.*?i Error th.*?ng do: 1\. AppID kh.*?ng ph.*?i Fusion \(d.*?ng nh.*? m PUN\)\. 2\. C.*? script n.*?o .*? da Destroy\(NetworkRunner\)\. 3\. L.*?i m.*?ng Photon\."\);', 
              r'Debug.LogError($"<color=orange>[Gợi ý Fix]</color> Lỗi Error thường do: 1. AppID không phải Fusion (dùng nhầm PUN). 2. Có script nào đó đã Destroy(NetworkRunner). 3. Lỗi mạng Photon.");', code)

code = re.sub(r'Debug\.Log\(\$"\<color=green\>\[Spawn\]\</color\> B.*?n da tham gia! Ch.*? t.*?i map\.\.\."\);', 
              r'Debug.Log($"<color=green>[Spawn]</color> Bạn đã tham gia! Chờ tải map...");', code)

code = re.sub(r'Debug\.LogWarning\(\$"\<color=orange\>\[Network\]\</color\> Ch.*? qu.*? h.*?p!"\);', 
              r'Debug.LogWarning($"<color=orange>[Network]</color> Chỗ quá hẹp!");', code)

code = re.sub(r'Debug\.LogWarning\(\$"\<color=orange\>\[Network\]\</color\> Prefab tr.*?ng, kh.*?ng th.*? .*? l.*?nh t.*?i \{hexPos\}\."\);', 
              r'Debug.LogWarning($"<color=orange>[Network]</color> Prefab trống, không thể đẻ lính tại {hexPos}.");', code)

code = re.sub(r'Debug\.Log\(\$"\<color=cyan\>\[Network\]\</color\> .*? g.*?i Init cho \{prefab\.name\} t.*?i \{hexPos\}"\);', 
              r'Debug.Log($"<color=cyan>[Network]</color> Đã gọi Init cho {prefab.name} tại {hexPos}");', code)

code = re.sub(r'Debug\.LogError\(\$"\<color=red\>\[Network\]\</color\> \{prefab\.name\} KH.*?NG C.*? component CivUnit!"\);', 
              r'Debug.LogError($"<color=red>[Network]</color> {prefab.name} KHÔNG CÓ component CivUnit!");', code)

code = re.sub(r'Debug\.Log\(\$"\<color=yellow\>\[Network\]\</color\> M.*?t ng.*?i choi v.*?a tho.*?t\."\);', 
              r'Debug.Log($"<color=yellow>[Network]</color> Một người chơi vừa thoát.");', code)

# Also fix the comments
code = code.replace('// LA-nh khYi ` u (Settler/T>ng) c a ng?i chi', '// Lính khởi đầu (Settler/Tướng) của người chơi')

with open(file_path, 'w', encoding='utf-8-sig') as f:
    f.write(code)

print('Fixed NetworkManager.cs')
