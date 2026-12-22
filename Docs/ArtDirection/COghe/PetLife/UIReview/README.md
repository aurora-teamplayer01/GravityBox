# COghe Pet Life · So sánh giao diện

[Mở bảng so sánh](review.html) · [Home pha vàng](home-compare.png) · [Home mực đen](home-black.png)

Ngày 18/12/2026. Trên nhánh `codex/coghe-pet-life`, HEAD `978076a5`, có các thay đổi E0–E10 và Ink Lab chưa commit. Đây là bản nghiên cứu để lựa chọn hướng thiết kế. Game, dữ liệu và bản cài đang dùng được giữ nguyên.

Chọn một trong bảy màn rồi bấm lên mẫu A, B hoặc C để so với bản cũ. Nhấn Esc để xem lại cả ba. Trên điện thoại, cuộn dọc để xem các mẫu. Các nút trong minh hoạ không chạy game. Màu xanh cạnh tiêu đề đánh dấu lựa chọn đề xuất cho từng màn.

## Lựa chọn

| Hướng | Lý do chọn | Đánh đổi |
|---|---|---|
| A · Men sứ | Giữ thao tác quen tay. Tranh và nhãn hệ trên Training giúp nhận trò ngay. | Home còn nhiều khối, tên 12 lọ khó đọc ở cỡ nhỏ. |
| B · COghe là trung tâm | Cho người chơi thấy biểu cảm và nhu cầu trước. Ưu tiên chăm ngay hoặc tiếp tục Campaign. | Phải chạm hồ sơ để xem số. Khi áp dụng, khung hình cần tự lùi cho các dạng E9–E10 có sừng và tua dài. |
| C · Trạm nghiên cứu | Giữ số đo và mục tiêu trên nền tối. Tốt cho màn có nhiều trạng thái và điều kiện. | Có nhiều ký hiệu hơn trên Home, cần tránh biến phòng nuôi thành bảng số liệu. |

Đề xuất dùng một bộ chữ, màu và nút của B xuyên suốt. Mượn bố cục tranh 2 × 2 của A ở Training, cách nhóm nhiệm vụ của C ở Campaign. Giữ tên phòng thật, phần thưởng và điều kiện từ game. Khi chưa đủ điều kiện, nút chính hướng tới việc cụ thể còn thiếu. Khi replay có thưởng, giữ số XP thật từng phòng. Danh sách dài cuộn bên dưới phòng kế tiếp.

## Căn cứ và thứ tự thử

1. [PetUI.cs](../../../../../Studies/PetLife/Assets/PetUI.cs) dòng 52–81 và 122–141. Canvas overlay dùng khung logic 390 × 844 theo vùng an toàn. ManropeBold còn nhận FontStyle.Bold từ cỡ 17. [PetEnamel.cs](../../../../../Studies/PetLife/Assets/PetEnamel.cs) dòng 71–74 và [LifeGame.cs](../../../../../Studies/PetLife/Assets/LifeGame.cs) dòng 435–448 vẽ tiêu đề lệch hai đơn vị. Thử một lớp chữ, một độ đậm thật và căn pixel nguyên khi đứng yên. Đặt ví sáng trên nền tối ổn định, nhất là [Training E0](shots/train-start.png).
2. [LifeGame.cs](../../../../../Studies/PetLife/Assets/LifeGame.cs) dòng 489–498 và [LifeInking.cs](../../../../../Studies/PetLife/Assets/LifeInking.cs) dòng 19–35. Hồ sơ x=11–219, y=15–97. Ink Lab x=205–253, y=32–80. Khi hiện cả hai, giao nhau 14 × 48 và lệnh tiêm nhận trước. Tách vùng, giữ nút tối thiểu 48 × 48. Chữ trên lọ cỡ 11–12 ở dòng 212 và 245. Bản B đề xuất một tên lớn ở đầu khay, dấu chọn rõ và tên trợ năng cho mọi màu. Bốn màu đã pha nên có vùng chọn riêng khi vào chế độ thay màu thứ năm.
3. [PetLabAtlas.cs](../../../../../Studies/PetLife/Assets/Editor/PetLabAtlas.cs) và [LifeLab.cs](../../../../../Studies/PetLife/Assets/LifeLab.cs). Atlas hiện dùng lọc bilinear, không nén. Huy hiệu E1+ nguồn 105 px cho 72 đơn vị, có thể cần 216 px ở tỷ lệ 3×. Tranh luyện tập nguồn rộng 234 px cho 177 đơn vị. Cần nguồn rõ hơn cho hình lớn, cắt đúng tỷ lệ, bỏ chi tiết nhỏ ở icon thay vì tăng kích thước mọi ảnh. Thử nét khử răng cưa cho cung và viền.
4. Giữ thao tác xoay trong phòng chăm. Giới thiệu vuốt trên vùng trống ở Home lần đầu. Ở phòng dùng dụng cụ, nút xoay cần mở vùng kéo riêng. Đổi lời nhắc thành lời nói, giữ nút có phản hồi rõ. Ẩn hoặc dịch lời nhắc nếu che sừng hay mắt lúc nhảy. Không sửa camera vật lý và độ nhạy kéo trong phòng kính.
5. [LifeCampaign.cs](../../../../../Studies/PetLife/Assets/LifeCampaign.cs) dòng 33–78 và [PetLifeModel.cs](../../../../../Studies/PetLife/Assets/Model/PetLifeModel.cs) dòng 651–657. Xem phòng trước khi trả phí. Chỉ trừ khi bắt đầu lượt hợp lệ. Độ sạch giảm tối đa 3 tuỳ mức còn lại. Cần phân biệt hao sạch với điều kiện vào chơi. Trong trận, hướng dẫn tĩnh như “Catch the next surface” nên có hình thức nhãn, không giống nút thao tác.

## Kiểm chứng và giới hạn

- Tạo bản Mac cô lập bằng Unity 6000.3.19f1 từ bản dựng Pet Life hiện hành. Chạy với hồ sơ tạm E0 và E2, cửa sổ 430 × 932 và ScreenCapture 2×. Xem Home, các phòng chăm, đồ chơi, hồ sơ, album, Ink Lab, Training, Campaign, tiến hoá và cài đặt. Ảnh `current-*` là giao diện cũ. Lượt ẩn Canvas lấy riêng cảnh trò chơi. Lượt `single-*` chỉ sửa chữ trong bản tạm, tắt tô đậm phụ và bóng lệch đồng thời làm tròn toạ độ chữ. Tên màu nhỏ vẫn khó đọc. Ảnh 2× cho phép xem kỹ, không tái hiện chính xác chữ Retina trên máy thật.
- Các phương án A/B/C là HTML, SVG và CSS. Khung B trên Home phóng cảnh mẫu 1,24 lần. Đạo cụ từ [bộ gốc](../../../../../Studies/PetLife/ArtSource/Props.png), hình trứng và tranh từ [mẫu phòng lab](../MobileUI/lab.png), Manrope từ [ProductUI](../../ProductUI/assets/Manrope-OFL.txt), biểu tượng [Lucide](lucide-LICENSE). Mở trong repo để đọc đường dẫn tương đối. Không cần mạng.
- Kiểm tra 7 màn × 3 lựa chọn × 5 cỡ cửa sổ trên Chromium, rộng 360, 390, 768, 1280 và 1512 px. Phần so sánh co đồng dạng theo khung dọc. Không phát hiện tràn ngang trang hay điều khiển ra ngoài khung trong các phép kiểm tra. Đây là kiểm tra trang duyệt, chưa xác nhận vùng an toàn, thao tác thật, màu hoặc hiệu năng trên thiết bị.
- Sau khi chọn mẫu, nên kiểm tra Home và Ink Lab trước trên iPhone và OPPO. Đo số lần chạm nhầm hồ sơ và lọ màu, thời gian tìm nút cho ăn và chơi tiếp, đọc sắc độ khi hạ độ sáng. So cùng tình huống E0 và E10, chân dung cao và rộng, không để tên dài tràn, giữ thao tác xoay và không đổi cơ chế.
