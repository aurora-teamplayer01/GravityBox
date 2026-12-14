# COghe · Từ tranh comic đến Unity 3D

Bản thử mỹ thuật trên nhánh `codex/coghe-pet-evolution`, phát triển cục bộ từ `b252e38b`. Đang chờ duyệt hình ảnh. Phần thử độc lập với game hiện hành, không đọc tiến độ, không tích hợp quảng cáo và không thay thế vật lý của slime.

[Mở bảng đối chiếu](review.html) · [Xem video](ComicPet.mp4) · [Xem toàn bộ tranh](../../../PLANS/pet-evolution/review-concept/index.html) · [Kế hoạch](../../../PLANS/COGHE_PET_EVOLUTION_PLAN.md)

## Chơi thử

Mở `Builds/ComicPet/Alien Pet Comic.app` trên Mac. Cửa sổ dọc có thể đổi kích thước.

- Ở bếp, kéo quả táo vào miệng, bấm táo hoặc nhấn Space. Quan sát ánh mắt bám theo quả táo, miệng ngậm lại và thanh no tăng. Khi mẫu trưởng thành đang bay, nhấn 2 để trở lại dáng ăn táo.
- Chạm mặt COghe, nhấn E hoặc phím 1, 2, 3 để xem ba hình thể. Kéo ngang nền bếp để xoay góc nhìn trong khoảng ±24°. Thả tay để trở về chính diện.
- Nhấn nắm đấm hoặc T để sang phòng tập. Giữ chuột cho kim chạy rồi thả trong vùng xanh. Đẩy đủ ba lượt thì bài tập tự bắt đầu lại. Nút tạm dừng ở góc phải. Mũi tên góc trái hoặc T trở về bếp.
- Ở bếp có nút âm thanh. Ba nút bọt, mặt trời và trăng thử bọt nước, góc nhìn tự xoay và ngủ ngay trong phòng hiện tại. Ba phòng chăm sóc còn lại chưa dựng.

## Đối chiếu với tranh gốc

| Mã tham chiếu | Ảnh gốc và kết quả | Điểm đạt | Chỗ còn khác |
| --- | --- | --- | --- |
| CARE-01 | [Bếp, ô đầu](../../../PLANS/pet-evolution/review-concept/care.png) · [So sánh](compare-feed.png) | Râu lệch, ba đốm má, hai nanh, mắt hướng vào táo, bát và đường kéo, màu ấm | Thân tròn và đều hơn tranh. Cạnh mực, bóng dưới bát và phản xạ trên gạch còn đơn giản. |
| TRAIN-01 | [Sức mạnh, ô đầu](../../../PLANS/pet-evolution/review-concept/training.png) · [So sánh](compare-push.png) | Khối bo tròn, nền phòng tập có chiều sâu, kim lực và mốc 2/3 thao tác được | Tư thế chống tay và nếp gồng chưa mạnh bằng nét vẽ. Nút góc trái đưa về bếp. |
| FORM-E | [Dơi tinh vân, hàng dưới ở giữa](../../../PLANS/pet-evolution/review-concept/evolution.png) · [So sánh](compare-hybrid.png) · [Góc nghiêng](orbit.png) | Cánh có gân, hai sừng cuộn, sáu tua, dấu má và chuyển động lơ lửng | Mặt to và dễ thương hơn tranh. Tua còn chạy theo nhịp riêng của khớp, chưa có độ trễ của mô mềm. |

Ảnh bên phải lấy trực tiếp từ Unity Player bằng ScreenCapture. Bên trái là phần tương ứng của tranh gốc, cắt bằng bố cục trang. Video ghép 384 khung hình của cùng bản Mac theo thời gian mô phỏng 30 hình/giây, dài 12,8 giây, không kèm âm thanh. Bản chạy có hiệu ứng âm thanh lấy từ game.

## Cách dựng

[Scene](../../../Assets/ComicPet/ComicStudy.unity) chứa tham chiếu tới các shader. [Bộ điều khiển](../../../Assets/ComicPet/ComicPetDemo.cs) dựng camera phối cảnh, tương tác và chuyển cảnh. [Mô hình](../../../Assets/ComicPet/InkPet.cs) dùng lưới tham số, bề mặt miệng bám theo mặt, cánh biến đổi ở điểm neo và các đường cong có tiết diện chạy dọc tua. [Shader](../../../Assets/ComicPet/ComicInk.shader) chia mảng sáng, viền theo hướng nhìn, chấm in và phản sáng. [Bếp](../../../Assets/ComicPet/Kitchen.cs) và [phòng tập](../../../Assets/ComicPet/PushGym.cs) dùng hình học thật. [HUD](../../../Assets/ComicPet/ComicHud.cs) vẽ riêng. Bóng tiếp xúc được giả lập. Tranh tham chiếu chỉ nằm ở trang so sánh.

Ba dáng là các trạng thái chọn sẵn trên một mô hình thử. Chưa nối với hệ hạt của gameplay, sinh hình theo chỉ số, tài nguyên, lịch chăm sóc hay lưu pet. Trước khi mở rộng sang các nhánh khác, cần thử khớp mặt, cánh và tua với bề mặt slime khi kéo dãn rồi đo trên điện thoại thật.

## Kiểm tra trên Mac

Unity 6000.3.19f1, Mobile URP, Metal, Apple M5, macOS 26.5.1. Player đặt mục tiêu 60 FPS, cửa sổ 450 × 800. Bỏ 120 khung đầu, lấy 400 khung liên tiếp mỗi cảnh, không ghi ảnh trong lượt đo. P95 là thời gian mà 95% số khung hình không vượt quá.

| Cảnh | Tris | Mesh | FPS TB | P50 ms | P95 ms | P99 ms | Cao nhất ms | Khung >33,33 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Bếp, chờ cho ăn | 55988 | 96 | 59.70 | 16.67 | 17.36 | 17.59 | 18.50 | 0 |
| Chuyển dạng và bay | 62078 | 108 | 59.70 | 16.67 | 17.30 | 17.58 | 18.76 | 0 |
| Tập đẩy khối | 56800 | 65 | 60.00 | 16.67 | 16.67 | 16.67 | 16.89 | 0 |

Thời gian lấy từ `Time.unscaledDeltaTime`, tính cả chờ khung hình. Tris và số mesh lấy từ các MeshFilter đang hoạt động, submesh đầu, trước khi loại bỏ vật thể ngoài khung hình. Số này không đo draw call, thời gian riêng của GPU hay chi phí của HUD. Chưa đo trên Android hoặc iOS.

Chạy thao tác tự động tại 450 × 800, [360 × 806](tall.png) và [600 × 800](tablet.png). Mỗi lượt kéo ăn 1 táo, đẩy thành công 3 lần, kiểm tra 9 trạng thái HUD gồm dừng, tiếp tục, quay lại, bọt, mặt trời, ngủ, cho ăn, tắt và bật tiếng. Các thao tác được mô phỏng trong Player qua logic xử lý con trỏ. Chuyển dạng và xoay trong clip dùng lệnh trực tiếp. Đã kiểm tra trang đối chiếu và phát video ở chiều rộng 390, 1024, 1050 px. [Số liệu và mã kiểm tra bản chạy](measurements.txt).

## Dựng lại

Chạy `python3 Tools/build_comic_pet_study.py` tại gốc dự án trên Mac đã cài đúng Unity và module macOS. Script sao chép scene thử, thiết lập URP và âm thanh cần dùng sang dự án tạm riêng rồi xuất app Mac ký ad hoc. Để lặp lại phép đo từ thư mục gốc, chạy

```sh
player="Builds/ComicPet/Alien Pet Comic.app/Contents/MacOS/ComicPet"
COMIC_PET_CAPTURE="$(mktemp -d)" COMIC_PET_PERF=1 "$player" -screen-fullscreen 0 -screen-width 450 -screen-height 800 -logFile /tmp/comic-perf.log
grep 'COMIC_' /tmp/comic-perf.log
```

Bỏ `COMIC_PET_PERF=1` để chạy kiểm tra tương tác và lưu hình. Thay bằng `COMIC_PET_VIDEO=1` để ghi chuỗi PNG. Khi chơi bình thường không đặt các biến môi trường này.
