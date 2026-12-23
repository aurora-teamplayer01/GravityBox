# COghe Pet Life · Kho hình dạng

> Lưu trữ ngày 23/12/2026. [Storm Lab](../PetStorm/README.md) thay thế hình học và luật mở cửa của C21–30 trong Pet Life. Giữ lại tài liệu này để đối chiếu bản cũ và bảng XP.

**[Mở bản duyệt tương tác](review.html)** · [Booster C01–30](EARLY.md) · [XP, chơi lại và tiến hoá](BALANCE.md) · [Sơ đồ dữ liệu](rooms.json)

**PF1 · 22/12/2026** · Pet Life đã có 30 phòng. Sơ đồ bên dưới ghi ý đồ thiết kế ban đầu. Xem [bố trí trong Unity và những thay đổi](MECHANISMS.md) cùng [kết quả chơi thử](../../../Verification/COghePetLife/Foundry/README.md). Giữ nguyên chiến dịch Spatial 65 màn của Alien Pet. Chưa bật quảng cáo.

## Bốn trợ lực trong bản chơi

Từ C03, COghe có thể nhận Sức mạnh, Khiên, Oxy và Checkpoint. Các hiệu ứng dùng chung trong lượt chơi. Vị trí được chọn theo đường bay, nhịp nguy hiểm và khoảng cách đến cửa. Xem [bảng vị trí từng phòng](EARLY.md), [khoảng bật và nước dâng](TIDES.md) và [ảnh chạy Unity](../../../Verification/COghePetLife/Boosters/review.html).

| Mốc | Điều người chơi học được |
|---|---|
| C01–02 | Thả để nhảy, chúi xuống khe. Chưa có trợ lực. |
| C03–04 | Vòng đỏ cho phép kéo vượt 100%, tối đa 150%. |
| C05–08 | Vòng xanh chặn tối đa ba lần va chạm với bọ. |
| C09–10 | Tận dụng lực dư khi vượt khu thùng hàng. |
| C11–15 | Trở về bệ cờ bằng cách giữ nút hai giây. C12 bắt đầu có laser. |
| C16–20 | Oxy kéo dài lượt lặn, khiên cản cá, lực bật giúp chống dòng ngược. |
| C21–30 | Kết hợp các công dụng với máy in, phao, nhánh rẽ và bốn khoảng bật xa dần cuối phòng. |

Chưa bật quảng cáo hay mua hàng. Các sơ đồ PF1 và mô phỏng cũ trong trang duyệt được lưu làm lịch sử ý tưởng. Quy tắc nhặt và hiệu ứng hiện hành theo bảng trên.

## Lộ trình C21–30

Chọn số phòng để mở hồ sơ đầy đủ. Bấm vào một hình trong [bản duyệt](review.html#C21) để đọc thông số. Các đường nối biểu thị thứ tự tương tác. Chấm nhỏ là vị trí dự trù, có thể bay qua mà không đáp. Chỉ cặp tiếp xúc ghi trong mạch mới buộc tác động. C20 có 26 lần bật trên tuyến kiểm thử. C21–30 có 27 đến 38 đoạn tham chiếu trong phòng trước cú thoát. Chưa đo số lần bật tối thiểu của người chơi.

| Hồ sơ | Người chơi phải nhận ra | Trợ lực và lý do | XP đầu / lại |
|---|---|---|---:|
| [C21 · Bé là chìa](C21/README.md) | Chính thân bé khớp với ổ. Có thể vòng xuống hai đĩa | Bệ laser sau đoạn lấy khuôn, checkpoint trước bốn cú xa | 351 / 117 |
| [C22 · Cánh cửa nặng](C22/README.md) | Chèn nêm hoặc đẩy thùng để đi trên cánh cửa | Giữ khiên cho laser sau chặng thang máy | 405 / 135 |
| [C23 · Chìa chìm](C23/README.md) | Mang dấu qua nước, mở van rồi đẩy phao hoặc tự nổi | Oxy và sức mạnh cho van chìm, khiên phòng cá | 468 / 156 |
| [C24 · Hai bản in](C24/README.md) | Đổi một dấu mỗi lần. Chổi làm mất dấu trên thân | Bệ cờ trước thang máy giúp thử lại phần cao | 540 / 180 |
| [C25 · Ổ khóa sống](C25/README.md) | Canh mí mắt mở hoặc dùng đường cân tải | Để dành khiên cho hai laser sau checkpoint | 624 / 208 |
| [C26 · Luồng ấm](C26/README.md) | Dải giấy báo nhịp nhiệt, khóa từ phía sau | Khiên cản laser, vẫn phải tự canh nhiệt | 720 / 240 |
| [C27 · Màn hơi](C27/README.md) | Đón hơi để đi lên rồi tránh nó lúc sang ngang | Kéo xa để vượt khoảng trống sau quạt | 831 / 277 |
| [C28 · Dây chuyền](C28/README.md) | Cố định toa để in, mở khóa rồi dùng lại toa | Khiên dự phòng giữa các chuyến toa | 957 / 319 |
| [C29 · Tách dòng](C29/README.md) | Nâng thùng bằng phao rồi dùng chính nó bịt hơi | Có bình oxy trước dòng ngược, checkpoint sau vùng nước | 1.101 / 367 |
| [C30 · Vượt phòng cách ly](C30/README.md) | Một nguồn, hai đường mở trục hơi, một cửa mái | Giữ sức bật và khiên cho đoạn cuối sau khi hai nhánh gặp nhau | 1.269 / 423 |

![C30 · nhánh lặn và nhánh máy in hội tụ trước trục hơi](C30/route.svg)

### Cách đọc bản đồ khi dựng xám

- Mã hai ký tự theo trục x và y, chữ a = 10, b = 11… Mỗi bước lưới ngang 350 mm và dọc 310 mm. Tâm đầu ở (230, 220) tính từ đáy trái. Ví dụ vị trí 94 ở C30 là (3380, 1460). Bảng `nodes` lưu tọa độ tuyệt đối trong hộp, không phản chiếu lần thứ hai. Điểm xuất phát là tâm thân. Cửa ra là tâm lỗ thật trên mặt kính, tách khỏi điểm lấy đà cuối.
- Hình thoi trên sơ đồ đánh dấu **bệ gần viên**, không đặt tâm vật phẩm trùng chốt. Bắt đầu thử cách mép đường chuẩn 80–100 mm về phía có chỗ, bán kính nhận 50 mm. Chừa khoảng với sao, thuốc, điểm điều khiển và hành trình quét. C30 tách hai cảm biến ra khỏi tâm Y theo hai hướng tới a3 và a5. Chia sẻ khóa tiêu trong vé. Sao giữa ở e1 và e5 dùng chung bit. Không ép người chơi qua cả hai nhánh.
- Tại từng bệ đón, đặt mặt kính vuông góc hướng tì cần thiết. Chỗ đổi tầng dùng cạnh kính, khay hoặc ray, không dựng sàn chắn ngang một cung xuyên qua nó. Quạt, chổi, răng và cá là vùng cần vượt, tuyệt đối không đặt bệ bắt dừng giữa đàn hoặc giữa luồng nóng. Điểm nghỉ lưu sau khi thân bám toàn bộ và vật động đã dừng. Chỗ có cánh cửa phải giữ khoảng trống cả đường lùi, không mở đóng xuyên đuôi.
- Camera dọc theo cả hai trục sau thả, cố định khi kéo. Nhìn được một chỗ đáp và vật cản kế tiếp, ghim chỉ báo ở viền khi cần. Kiểm tra tỷ lệ 16:9, 19,5:9 và tablet 4:3 ở hướng dọc, chừa vùng an toàn và nút pause. Phóng to từng pha chỉ có trong tài liệu xem trước. Chấm, mũi tên đường giải và số tọa độ trên sơ đồ không đưa vào HUD game.
- Ngưỡng thiết kế ở lực 100% gồm ≤ 2 giây trên dải bám 2,8 giây, < 3,75 giây giữa hai lần thở hoặc làm mát và < 1 giây qua đàn cá có ân hạn 1,44 giây. Các số liệu lặn C16–20 [đã đo](../../../Verification/COghePetLife/Tide/README.md) chỉ làm đường cơ sở. Phải thử riêng áp lực khi người mới dừng để ngắm và khi đã mang tới ba ký sinh. Cấp thuốc miễn phí ngay bờ xuất phát trước đường nhảy dài.
- C21 dạy khuôn, C22 đổi công dụng sang nêm, C23 phối hợp nước. C24 có hai chổi trong cùng màn, cho thử chổi đầu trong tầm máy in lại. C25 ghép nhịp mi với đối trọng, nước trong hộp phao kín. C26 nới chỗ nghỉ khi học nhiệt. C27 bắt đổi mục đích của hơi, C28 lệch pha hai vòi 1,7 giây, C29 đổi môi trường, C30 kết hợp không thêm luật. Đo thử bằng số quyết định, tỷ lệ hụt và thời gian mất khi sai, tránh tăng độ khó chỉ bằng số chốt.

## Vì sao cần chỉnh cả thang cấp

Dòng XP đang chạy là 8 hoặc 20 và có điều kiện theo lượt ôn. Đề nghị mới dùng bội ba, mỗi lần thắng đầu tăng **ít nhất 15%** so với phòng trước. C01–03 lần lượt 3, 6, 15, vẫn đủ 24 trước khi ăn, tắm, chơi. Mọi lần thắng lại chính thức trả đúng ⅓, không giới hạn theo ngày hoặc phòng được đề xuất. Ví dụ C30 trả 1.269 rồi 423, 423… Thua, thoát hay bấm Retry chưa nhận XP. Đủ ba sao và thắng vẫn cộng riêng 3 Drops. Không cộng điểm bốn môn.

Qua 30 phòng một lần được 9.267 XP, với ngưỡng hiện tại tương đương Lv233. [Thang đề xuất và 14 lịch mô phỏng](BALANCE.md) đưa cùng lượng XP tới Lv46, giữ điều kiện E1/E2. Ở 4 lượt mỗi ngày, xen kẽ Campaign và Training, E10 dự kiến ngày 90–91. Nếu chỉ chơi lại màn trả cao nhất, lượng XP tăng mạnh nhưng ngày nuôi, tài nguyên và điểm tập vẫn giữ nhịp lột xác. Đây là lựa chọn cân bằng để thử cùng bảng thưởng mới.

**Rủi ro lớn nhất** là sau C30 còn khoảng 77 ngày trước E10 ở nhịp này. Dùng hai mục tiêu ôn riêng ghi trong mỗi hồ sơ. Lượt đầu sau khi thắng gợi ý thử kỹ năng hoặc nhánh chưa dùng. Lượt tiếp gợi ý làm chủ nhịp hoặc giữ đủ sao. Sau đó gợi ý cách bảy vị trí, ưu tiên phòng chưa đạt ba sao, người chơi vẫn tự chọn. Không đổi hình học bí mật, không trừ ⅓ XP vì bỏ mục tiêu. Lưu huy hiệu theo kỹ năng vào album của pet, không cộng tiền hay thêm quyền lợi. Đây chỉ là cách kéo dài trải nghiệm. Nếu nhiều người bỏ ngay sau boss hoặc chỉ ôn C30, cần thêm phòng trước khi mở dài hạn.

## Đề bài PF1 trước khi dựng thử

Danh sách dưới đây ghi kế hoạch ban đầu. Đối chiếu [các thay đổi khi dựng](MECHANISMS.md) và [đường chạy Unity](../../../Verification/COghePetLife/Foundry/README.md) để biết những phần đã chạy thật.

1. [LifeBuild](../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) và [TankLayout](../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) thêm S121–130, giữ ID cũ và thêm trang thứ ba. Tách cờ nước, cửa mái, cửa sàn, nhiệt khỏi phép so số phòng. C23, C29 và đường dưới C30 có nước. Chỉ C29 và C30 cần đổi từ bể sang hốc khô trước khi tính nhiệt. C25 không kích hoạt bơi.
2. [GlassCircuit](../../../../Studies/PetLife/Assets/GlassCircuit.cs) đang đếm chốt tuyến tính. Thêm nhóm điều kiện theo mạch. Dấu cách là chuỗi chạm, / là hai nhánh cùng mở một đầu ra. Giữ kiểm tra ít nhất hai hạt tì đúng mặt. Được qua nhánh bất kỳ thì chốt một lần. Không tăng bộ đếm từ booster. Khóa cơ quan khi bệ đang di chuyển. Trạng thái tạm chỉ có một dấu khuôn. Đổi hình qua hạt với giới hạn biến dạng, giữ va chạm chuẩn. Xóa dấu khi qua ổ hợp lệ, kết thúc tuyến thay thế hoặc nhận dấu mới.
3. [TankChamber](../../../../Studies/PetLife/Assets/TankChamber.cs) cần tách mốc khô khỏi điểm thở. Lưu ID vé, mạch đã chốt, bờ an toàn, nhánh, dấu in, vị trí kiện/toa, sao, trợ lực đã nhận/tiêu. Lúc tắt app, hủy lệnh kéo và không để bẫy chạy ngầm. Khi vào lại, giữ quyền cũ và vật đã chốt. Retry sau thua giữ vé, áp quy tắc tiêu vật phẩm trong [EARLY](EARLY.md), không cộng trùng.
4. [PetArchive](../../../../Studies/PetLife/Assets/Model/PetArchive.cs) v14 kiểm XP chẵn, nên XP lẻ như +3 có thể làm hồ sơ mới bị loại. Khi tích hợp, nâng v15 đọc song song v14, giữ mức và phần trăm thanh cấp, dùng XP 64 bit. 30 phòng dùng 30 bit hoàn thành và 60 bit điểm sao. Không dùng 32 bit đánh dấu toàn bộ bệ của một phòng. Đồng bộ giá và hiệu ứng lên nhiều cấp trong Home, thẻ chọn, màn thắng và kiểm thử. Không cập nhật chỉ một điểm trả thưởng.
5. Thử trước C03/C04, C21 và C26. Khi ổn, dựng phần còn lại. Dùng cùng lực và va chạm, kiểm tra lượt thật, đường đi lạc, tắt mở, chơi lại, phủ trợ lực, thử E0/E10, save cũ và máy thật theo hồ sơ. Tách mã nghiệm khỏi runtime. Bản game 20 phòng vẫn là đường đối chứng.

## Kiểm tra và tái tạo

Từ thư mục này, chạy `python3 balance.py` rồi `python3 foundry.py` bằng Python 3.10+ không cần gói ngoài. [Dữ liệu XP](economy.json), [mười sơ đồ và mạch](rooms.json), hồ sơ C21–30 và [bản duyệt một tệp](review.html) được sinh từ [mô hình cân bằng](balance.py), [dữ liệu phòng](foundry.py) và [mẫu giao diện](review.in.html). Có thể gửi riêng `review.html` và mở ngoại tuyến.

- Kiểm tra 15 tuyến nhân hai trạng thái nhặt/bỏ, gồm năm phòng có lối rẽ. Cả 30 trường hợp đều có bản nhặt ba sao và bản bỏ qua toàn bộ sao. Cả hai đều qua mạch. Loại 278 trường hợp thiếu chốt bắt buộc hoặc chưa đủ thân trong mô hình. Kiểm thêm khoảng cách điểm liền nhau, mốc áp lực dự toán và góc cửa.
- Riêng bộ kiểm tra Python chưa mô phỏng solver 32 hạt, chuyển động bệ, lực nổi, quạt, kẹt đuôi hoặc tín hiệu chạm thực tế. Không dùng kết quả trên để kết luận màn đã qua trong Unity.
