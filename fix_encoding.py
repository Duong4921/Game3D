import os
import re

files_to_fix = [
    r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\MiniCiv_NetworkManager.cs',
    r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivUnit.cs',
    r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivCity.cs',
    r'D:\UnityProjects\MiniCiv\Assets\Scripts\UI\CivUIManagerV2.cs'
]

replacements = {
    'Ã„â€šang': 'Đang',
    'kÃ¡ÂºÂ¿t': 'kết',
    'nÃ¡Â»â€˜i': 'nối',
    'vÃƒÂ o': 'vào',
    'phÃƒÂ²ng': 'phòng',
    'ThÃƒ nh': 'Thành',
    'cÃƒ ng': 'công',
    'Ã„â€˜ÃƒÂ£': 'đã',
    'gÃ¡Â»Â i': 'gọi',
    'tÃ¡ÂºÂ¡i': 'tại',
    'BÃ¡ÂºÂ¡n': 'Bạn',
    'tham': 'tham',
    'gia!': 'gia!',
    'ChÃ¡Â»Â': 'Chờ',
    'tÃ¡ÂºÂ£i': 'tải',
    'LÃƒÂ­nh': 'Lính',
    'khÃ¡Â»Å¸i': 'khởi',
    'Ã„â€˜Ã¡ÂºÂ§u': 'đầu',
    'cÃ¡Â»Â§a': 'của',
    'ngÃ†Â°Ã¡Â»Â i': 'người',
    'chÃ†Â¡i': 'chơi',
    'TÃ¡ÂºÂ§m nhÃƒÂ¬n': 'Tầm nhìn',
    'ChÃ¡Â»â€° sÃ¡Â»â€˜ cÃ†Â¡ bÃ¡ÂºÂ£n': 'Chỉ số cơ bản',
    'TÃ¡ÂºÂ¡m thÃ¡Â»Â i Ã„â€˜Ã¡ÂºÂ©y lÃƒÂªn 10 MP Ã„â€˜Ã¡Â»Æ’ lÃƒÂ­nh chÃ¡ÂºÂ¡y bao sÃƒÂ¢n': 'Tạm thời đẩy lên 10 MP để lính chạy bao sân',
    'ThÃ¡Â»Â£ xÃƒÂ¢y': 'Thợ xây',
    'Ã„Â Ã¡Â»â€œ hÃ¡Â»Â a': 'Đồ họa',
    'ThÃ¡Â»Â§y chiÃ¡ÂºÂ¿n': 'Thủy chiến',
    'TÃƒÂ u Ã„â€˜Ã¡Â»Æ’ Ã„â€˜i trÃƒÂªn nÃ†Â°Ã¡Â»â€ºc': 'Tàu để đi trên nước',
    'Kho TÃ i nguyÃªn ThÃ nh phá»‘': 'Kho Tài nguyên Thành phố',
    'Táº§m nhÃ¬n': 'Tầm nhìn',
    'LÃnh': 'Lính',
    'khá»Ÿi': 'khởi',
    'Ä‘áº§u': 'đầu',
    'cá»§a': 'của',
    'ngÆ°á» i': 'người',
    'chÆ¡i': 'chơi',
    'Ä ang': 'Đang',
    'káº¿t': 'kết',
    'ná»‘i': 'nối',
    'vÃ o': 'vào',
    'phÃ²ng': 'phòng',
    'ThÃ nh': 'Thành',
    'cÃ´ng': 'công',
    'Ä‘Ã£': 'đã',
    'gá» i': 'gọi',
    'táº¡i': 'tại',
    'Báº¡n': 'Bạn',
    'Chá» ': 'Chờ',
    'táº£i': 'tải',
    'D? ch?': 'Di cư',
    'v?a c?m c?c d?ng thnh ph? m?i!': 'vừa cắm cọc dựng thành phố mới!',
    'D? Lnh T?t': 'Đẻ Lính Tốt',
    'Da d? thnh cng': 'Đã đẻ thành công',
    't?i t?a d? Hex:': 'tại tọa độ Hex:',
    'LA-nh khYi ` u (Settler/T>ng) c a ng?i chi': 'Lính khởi đầu (Settler/Tướng) của người chơi',
    'D? Lnh T?t': 'Đẻ Lính Tốt',
    'bo lc': 'bạo lực',
    'Bo lc': 'Bạo lực'
}

for file_path in files_to_fix:
    if not os.path.exists(file_path): continue
    
    with open(file_path, 'r', encoding='utf-8') as f:
        code = f.read()

    for k, v in replacements.items():
        code = code.replace(k, v)
        
    with open(file_path, 'w', encoding='utf-8-sig') as f:
        f.write(code)

print('Done decoding files.')
