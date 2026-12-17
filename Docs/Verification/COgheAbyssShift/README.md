# COghe · Đèn vực sâu · Chuyển hình trong màn chơi

[Trang xem thử](review.html) · [Video E3](play.mp4) · [Nhật ký](results.txt) · [Dựng lại](../../../Studies/AbyssPlay/README.md)

Bản thử độc lập ngày 16/12/2026, chờ đánh giá hình ảnh. Chạy trên macOS 26.5.1, Apple M5, Metal, Unity 6000.3.19f1. Nhánh thử nghiệm dùng mã tại `32cbe42c` cùng các thay đổi cục bộ và ba màn Slime lấy từ `8223e30e9354100915e439121fa9e1d95ab98720`. Bản phát hành và bản so sánh A/B được giữ riêng.

## Thử trên Mac

Mở `Builds/COghePetLife/COghe - Abyss Shift.app`. Chọn **1** để bật và bám tường ở S1, **2** để chui khe thấp ở S5, **3** để nảy trên đệm ở S6. Kéo ngược hướng muốn bật rồi thả. **E** đổi giữa E0, E3 và E9. **X** hiện hạt vật lý. **V** bật hoặc ẩn ô cận cảnh. **R** thử lại và **P** tạm dừng. Bản thử không lưu tiến trình.

Dựng từ thư mục gốc với `python3 Tools/build-abyss-play.py --hybrid`. Mã bản thử là `coghe_abyss_shift`. Tạo hình dùng lại tỷ lệ Đèn vực sâu qua Anatomy.cs cùng da và vây dựng bằng mã trong URP (Skin và Fronds).

## Những gì cần quan sát

- Chờ và lấy đà trên mặt kính rộng. COghe giữ đầu, mắt, cổ và vây theo dáng ở phòng nuôi. Mặt bám quyết định hướng đứng. Tâm các hạt vật lý có thể vẫn nằm thấp sau khi ra khỏi khe.
- Bật, trượt hoặc chui qua lỗ. Cùng một bề mặt chuyển dần từ dáng nghỉ sang trường mật độ của 32 hạt. Vây và râu thu vào. Giọt mực bay có đuôi theo đà. Gần kính và trong hầm, từng hạt và liên kết quyết định đường viền.
- Khi bám ổn định bằng ít nhất hai hạt, tốc độ dưới 0,08 m/s và hướng đã ổn định trong 0,105 giây, cơ thể bắt đầu dựng lại. Khe thấp dưới 7,4 cm giữ dạng lỏng tới khi có ít nhất 8,1 cm theo hướng mọc đầu. Hai ngưỡng khác nhau giúp tránh nhấp nháy gần mép khe. Ô cận cảnh cho thấy COghe tái tạo sau khi cả 32 hạt thoát.
- Vây chỉ dùng cho hình ảnh. Cơ thể vật lý, lực bật, va chạm và điều kiện thắng của Slime được giữ nguyên. Bước vật lý là 1/120 giây.

## Kết quả trong ứng dụng macOS

| Lượt chính | Nhịp ghi | S1 · bám tường | S5 · khe 3,5 cm | S6 · đệm nảy |
|---|---|---|---|---|
| E0 | 30 Hz | Thắng, 2 cú bật | Thắng, 4 cú bật, thấp nhất 3,22 cm | Thắng, 1 cú bật và 1 lần nảy |
| E3 | 60 Hz | Thắng, 2 cú bật | Thắng, 4 cú bật, thấp nhất 3,16 cm | Thắng, 1 cú bật và 1 lần nảy |
| E9 | 30 Hz | Thắng, 2 cú bật | Thắng, 4 cú bật, thấp nhất 3,22 cm | Thắng, 1 cú bật và 1 lần nảy |

9/9 tổ hợp đạt bằng lệnh kéo và thả qua đường nhập của trò chơi. Chiều cao lúc nghỉ của cụm vật lý là 6,76 cm, đo riêng với đầu và vây trang trí. Ở S1, trọng số dạng lỏng đạt ít nhất 95% sau 0,133 giây từ lúc bật và xuống dưới 5% sau 0,567 giây kể từ khi bám lại. Mẫu trong khe S5 đều giữ dạng lỏng.

Hai lượt bổ sung đi qua đủ ba màn. Một lượt E9 ở 720 × 1612, nhịp 30 Hz, hiện hạt và tắt ô cận cảnh, thả ngoài vùng chơi rồi thử lại. Một lượt E3 ở 720 × 1280, nhịp 60 Hz để quay video 1.173 khung hình. Cả 15 lần hoàn thành đều đưa đủ 32 hạt qua lỗ. Đối chiếu 4.161 lần trước và sau khi vẽ không phát hiện thay đổi vị trí hoặc vận tốc hạt. Các lần mô phỏng độc lập có thể cho quỹ đạo và thời gian hoàn thành khác nhau.

Đây là nhịp ghi cưỡng bức phục vụ kiểm tra chuyển động. Chưa đo FPS thực trên di động. Không ghi nhận ngoại lệ khi chơi. Sau khi bộ kiểm tra báo hoàn tất, Unity có cảnh báo dọn luồng “may have been prematurely finalized” khi thoát giống bản A/B. Các lần chạy hoàn tất thành công.

## SHA-256

- COghe-Abyss-Shift-macOS.zip `b15c506ac494ce35937e46e897e4e82aab5a96602424a75c0a0225c5cdb4e9b6`
- Abyss Shift `8f8669e344ba8b9876042c93afb840e76c8236d308beb9c0f8efb7047070daea`
