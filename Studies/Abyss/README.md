# COghe · Đèn vực sâu

[Ảnh chạy thật và kết quả](../../Docs/Verification/COgheAbyssLiquid/review.html) · [Thiết kế](../../PLANS/pet-life/ABYSS.md)

Bản thí nghiệm cho phòng nuôi trên macOS, cùng một COghe ở ba mốc E0, E3 và E9. Bấm **1**, **2**, **3** để chuyển hình thái. Mỗi mốc mở ở ngân sách điểm đầy đủ. Bấm số hạt bên trái hoặc **B** để thay số điểm phụ ngay trên một hình thái. Kéo phần thân để so độ đàn hồi. Ở E3 và E9, thử kéo giọt đèn. **X** bật hoặc tắt sơ đồ vật lý. **C** đổi giữa chính diện và góc nghiêng, **H** ẩn/hiện thanh công cụ. **Space** cho ăn, **F** khép hay xoè vây E9, **R** đặt lại hình thái, **M** tắt/bật tiếng. Có thể chạm quả táo có sẵn của E3 hoặc kéo táo tới miệng. Không có lưu tiến độ.

## Dựng lại

Từ thư mục gốc trên macOS có Unity 6000.3.19f1 và module macOS, chạy `python3 Tools/build-abyss.py`. Tool lấy phiên bản Unity từ ProjectVersion.txt, đồng bộ nguồn vào `Artifacts/AbyssUnity`, dựng scene `Assets/Abyss.unity` và xuất `Builds/COghePetLife/COghe - Abyss Liquid.app`. Có thể mở project tạm đó trong Unity để xem hierarchy khi Play. Sửa mã gốc ở `Studies/Abyss/Assets/Abyss`. Lần đồng bộ sau sẽ ghi đè phần bản sao trong cache.

## Cấu trúc của bản Liquid

- `AbyssCore` dùng lại `CohesiveOrganism` của game. Lõi gồm 32 hạt có khối lượng, va chạm và liên kết đàn hồi. Phòng nuôi thêm lực hồi về dáng nghỉ và lực nâng ở 120 Hz. Tỉ lệ từ mét sang không gian hiển thị là 22,45. Mười hạt trải trên bàn, sáu hạt tạo cổ, mười sáu hạt tạo đầu, má và hàm. Vị trí nghỉ dùng để tính lực. Khi ấn, hạt gần tay nhận lực mạnh hơn, các hạt còn lại có thể trượt và đổi liên kết.
- `Mantle` đọc các vị trí sau mô phỏng. `LiquidField` cộng trường mật độ của từng hạt theo cùng hàm bậc ba và ngưỡng 0,48 của bản cũ. Bản này dùng miền ảnh hưởng elip, mở rộng theo chiều ngang khi bị ép. Khi các hạt ở xa nhau, bộ dựng hình nội suy thêm mẫu dọc liên kết chịu kéo. Hai mẫu trừ mật độ tạo rãnh giữa các thùy hàm. Mẫu nội suy và rãnh không làm tăng số hạt vật lý.
- Lưới hiển thị được dựng mới từng khung bằng Surface Nets và Burst, kể cả vùng mặt. Mắt, đốm sáng và răng là chi tiết vật liệu, lấy trục từ vị trí các cặp hạt. Vây và râu dùng dải bề mặt riêng có thể uốn. Chúng không tham gia va chạm. Kéo râu có điểm mô phỏng sẽ truyền một phần lực kéo về gốc.
- Cả ba mốc có thêm tám điểm cho tua đỡ táo. E0 có râu đi theo tư thế đầu. E3 có thêm 16 điểm cho râu và gân vây. E9 có 32 điểm gồm cả hai tua sát mặt bàn. Góc trái ghi số hạt lõi + số điểm phụ. Phím **B** đưa E3 và E9 lần lượt về 8 và 24 điểm phụ. Tua ôm táo và các gân được mô phỏng riêng, không tham gia tính khối lượng hay tạo thêm thân cứng.
- Vật liệu URP tính viền, phản sáng, vân và phát quang. Phản chiếu trên bàn được ước lượng theo dáng và vị trí. Chamber.png là lớp phông xa duy nhất. Âm thanh lấy từ COgheAudio. Phòng thử không tích hợp quảng cáo, không dùng dữ liệu nuôi hay tiến trình chiến dịch.

## Đo trong Player

Chạy tệp thực thi trong `.app` bằng Terminal. Đặt `ABYSS_CAPTURE` thành đường dẫn tuyệt đối đến thư mục ảnh để chạy kịch bản kiểm tra 30 Hz mô phỏng. Đặt `ABYSS_PERF=1` để đo khung hình thực, bỏ 120 khung làm nóng và lấy 400 khung mỗi hình thái. Muốn đo chế độ ít điểm hơn, thêm `ABYSS_LEAN=1`. Đặt `ABYSS_MOVIE=1` cùng `ABYSS_CAPTURE` để xuất chuỗi ảnh minh hoạ. Tất cả chế độ tự động đều tắt tiếng và tự thoát. Khi chạy thủ công, app mở ở E3 với âm thanh.

## Nguồn phông phòng nuôi

ImageGen dựng riêng phông tĩnh từ [tranh E3](../../Docs/ArtDirection/COghe/PetLife/2026-12-16/a-abyss.png). Câu lệnh tạo phông được giữ để lần sau dễ thay đổi.

> Create a BACKGROUND ONLY plate for our Unity game from this image. Remove the creature completely, remove all tentacles, liquid slime, shadows and apple, and remove foreground table entirely. Reconstruct ONLY the clean empty underwater industrial laboratory wall behind it in the exact same art direction. A tall vertical 9:16 full bleed empty environment, soft cinematic underwater dust, softly defocused copper pipes at the left and bold caged industrial amber tungsten lamp at the very far left at 25% height, large circular thick bolted porthole in the upper right corner with turquoise sun shafts entering from the top right through water into a moody teal haze in the center. Leave central and lower parts of the image clean and simple, blue-green softly illuminated fog that dark silhouette will be clearly visible against. Restrained exquisite aged metal, blue-black teal and restrained warm amber accents. Soft cinematic gentle focus falloff, distant depth behind the glass, art directed like a premium stylized 3D fantasy mobile game. No tables, no horizontal floor, no object in middle, no sea life, absolutely no character, no apple, no text, icons, frames, HUD, or people.
