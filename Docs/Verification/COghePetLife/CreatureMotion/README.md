# COghe · Chuyển động cơ thể

18/12/2026 · [Xem hai bản cùng lúc](review.html) · [So sánh cận cảnh](Compare.mp4) · [Chơi trong Unity](COghe.mp4)

## Thử bằng tay

- Ở Home, chờ khoảng hai giây để xem COghe bò. Nhìn phần da tiếp xúc với sàn. Phía trước vươn ra, bám lại, phía sau mới thu về. Chạm giữa nhịp để xem thân dừng và mép mềm co lại.
- Vuốt ngang khoảng một bề rộng đầu. Giữ tay trên một má, chuyển chậm sang má kia rồi thả. COghe nghiêng theo, nhắm mắt và ngẩng cằm. Chờ thêm một nhịp rồi xoay phòng bằng thanh 360°.
- Trong bếp, di chuyển quả táo qua hai bên trước khi cho ăn. Trong phòng tắm, đưa xà phòng và khăn qua má. Ở Glass House, thử bật vào sàn và tường với lực khác nhau.
- Đổi sang hồ sơ thử E9 để quan sát đầu, sừng và xúc tu khi đổi hướng. Kích cỡ và cấu trúc khác nhau tạo ra độ trễ khác nhau.

## Chuyển động

- `LifeRoam` tính hai điểm bám lệch pha trên mặt sàn. Vị trí giữa chúng dẫn thân. Khoảng cách quyết định độ giãn phần mềm sát đất. Góc máy không tạo gia tốc giả cho đường bò.
- `LifeBodyPhysics` lấy chênh lệch vận tốc, giải hai dao động có giảm chấn cho cổ và phần ngọn. Mỗi lần chuyển cảnh, đổi bài hoặc dịch chuyển đột ngột sẽ đặt lại lịch sử chuyển động. Nhịp thở theo mức vận động, độ mệt, tuổi và giấc ngủ.
- `LifeAttention` tách hướng mắt khỏi hướng hộp sọ. Thời gian chớp dùng chuỗi riêng theo cá thể. `LifeReaction` nhận chiều vuốt và thời gian giữ để biểu diễn cử chỉ tựa má.
- `HybridSkin` và `SpeciesBody` dùng cùng phép biến dạng cho các điểm nối và tâm mắt phụ. Má lún theo hướng tiếp xúc trong hệ tọa độ của đầu. Nghiêng thân khi bám sàn được phân bố qua cổ thay vì xoay cả đáy. Hình thái cũ có chuyển động trễ cho mang và xúc tu.
- Khi bay trong Glass House, 32 hạt và cơ chế chui khe vẫn quyết định hình dạng chất lỏng. Lúc đầu hiện lại, độ nén phụ thuộc vận tốc tới theo pháp tuyến bề mặt. Không thêm lực, hạt vật lý, collider hay đổi vị trí đích. Chế độ giảm chuyển động bỏ qua quán tính, biến dạng do vuốt và liếc tìm mục tiêu.

## Kiểm tra

Unity 6000.3.19f1, macOS 26.5.1 arm64, nhánh `codex/coghe-pet-life` trên nền `978076a5` kèm các thay đổi địa phương. Mỗi lượt dùng hồ sơ tạm. Chạy từ thư mục gốc.

| Lệnh | Phạm vi đã kiểm tra |
| --- | --- |
| `python3 -B Tools/build-pet-life.py` | Build macOS trong Builds/COghePetLife |
| `bash Tools/Tests/PetPlayer.sh creature-film` | Hồi đàn hồi tại 15, 30, 60, 90, 120 Hz với ba mức trưởng thành, đứng yên, dừng, tiếp đất, ngắt, lực vuốt, hướng mắt, bốn trò chơi, giảm chuyển động |
| `bash Tools/Tests/PetPlayer.sh roam` | E0 và E9, chân bám, cử động hai chiều, chạm giữa bước, vuốt kéo dài, đổi má, nhấc tay, điểm cảm xúc, kiệt sức |
| `bash Tools/Tests/PetPlayer.sh motion` | Chín lần tiến hóa, ngắt, xem lại, giảm chuyển động, sáu thức ăn, phản ứng khi no |
| `bash Tools/Tests/PetPlayer.sh orbit` | 504 góc nhìn cho mỗi khung hình điện thoại và tablet trên Mac, E0/E3/E9, bảy phòng |
| `bash Tools/Tests/PetPlayer.sh wash` và `toys` | Tắm ở 60 và 15 Hz, 27 lượt thử đồ chơi |
| `bash Tools/Tests/PetPlayer.sh mini-games` và `memories` | 16 bài mới, 3.072 lượt giải theo seed và nhịp khung hình, 960 góc ảnh album cho mỗi tỷ lệ màn hình |
| `bash Tools/Tests/PetPlayer.sh all` | Cốt truyện, 24 bài thường và bảy bài Glass House ở E0 và E9. Mỗi lượt thoát kính kiểm tra đủ 32 hạt |
| `sh Tools/Tests/PetGestures.sh`, `PetLife.sh`, `PetGlassIntro.sh` | 1.728 lượt giải bài thường, 192.123 kiểm tra mô hình và 8.958 kiểm tra phần mở đầu |

Đợt kiểm tra Glass House, mini game và album dùng bản đã có cơ chế quán tính trước lần tinh chỉnh cuối ở Home và giấc ngủ. Đợt cuối chạy lại các tình huống chăm sóc và quay phim. Log trong `Artifacts/PetLifeRuns` và `Artifacts/PetCreatureMotion`. Không dùng tốc độ quay để suy ra hiệu năng trên điện thoại.

## Video

- `Compare.mp4` đặt bản trước bên trái, bản mới bên phải. Hai bản chạy cùng kịch bản `care-reel` và `motion-reel` ở 540 × 1080. Ghép theo thời điểm mở từng cảnh, cắt cận thân và bỏ tiếng. Hành động tắm tính theo những điểm chạm trên da nên thời gian có thể lệch vài khung. Cảnh E9 căn lại theo thời điểm trở về Home.
- `COghe.mp4` ghi toàn màn hình theo kịch bản `creature-reel`, dùng âm thanh game ghép theo thời điểm phát hiệu ứng. Các cảnh chuyển thẳng giữa hồ sơ và bài tập để dễ quan sát. Trò chơi dùng thao tác mô phỏng qua đường nhập liệu của Unity. Video ghi cố định ở 30 khung hình mỗi giây.
