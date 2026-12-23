# Storm Lab · kiểm thử Campaign 21–30

**23/12/2026** · [So sánh 10 video](review.html) · [Tóm tắt 31 giây](highlights.mp4) · [Thiết kế từng phòng](../../LevelDesign/COghe/PetStorm/README.md) · [Dữ liệu từng lượt](runs.tsv)

## Chơi thử trên iPhone

Xcode đã cài và mở **2026122303** trên iPhone 13 Pro Max. Đã đọc lại đúng mã bản dựng từ máy và kiểm tra tiến trình sau khi vào game. Bản iOS Release dùng Campaign Lab, mở 40 phòng trên hồ sơ E4 tạm. Không xóa hồ sơ chơi chính. Đã kiểm tra chữ ký, dữ liệu của 40 cảnh cùng cảnh khởi động và đối chiếu ba tệp chương trình sau khi đóng gói IPA.

Vào **Campaign → 21–30**, giữ bản đồ nhỏ để nhìn bố cục. Mỗi phòng có ba chốt độc lập. Chạm đúng mặt chốt làm đổi ký hiệu, chốt đã sáng giữ nguyên trong lượt. Khi đủ ba chốt mới có thể thoát. Có thể thử tự tìm đường trước khi mở các video phía trên.

## Hành trình đã chạy được

Unity trên macOS phát lại thao tác kéo và thả qua bộ điều khiển của game. Mỗi cột ghi số cú phóng của một lượt **thắng** sau khi kiểm tra Retry. Không dịch chuyển hạt tới đích, không sửa trạng thái chốt để qua bài. 30 Hz dùng cấu hình tắt trợ lực, 60 Hz cho phép thu vật phẩm bình thường. Đây là hai nhịp thời gian mô phỏng. Chưa đo FPS trên iPhone cho bản này.

| Phòng | Cú phóng 30 Hz | Cú phóng 60 Hz | Chốt | Hạt thoát |
| --- | ---: | ---: | ---: | ---: |
| [C21](review.html#c21) | 6 | 6 | 3/3 | 32/32 |
| [C22](review.html#c22) | 9 | 9 | 3/3 | 32/32 |
| [C23](review.html#c23) | 8 | 8 | 3/3 | 32/32 |
| [C24](review.html#c24) | 8 | 9 | 3/3 | 32/32 |
| [C25](review.html#c25) | 14 | 14 | 3/3 | 32/32 |
| [C26](review.html#c26) | 10 | 10 | 3/3 | 32/32 |
| [C27](review.html#c27) | 13 | 12 | 3/3 | 32/32 |
| [C28](review.html#c28) | 13 | 13 | 3/3 | 32/32 |
| [C29](review.html#c29) | 11 | 11 | 3/3 | 32/32 |
| [C30](review.html#c30) | 10 | 11 | 3/3 | 32/32 |

Các số trên không phải kỷ lục hay số cú bắt buộc. Kết quả một cú nảy phụ thuộc điểm tiếp xúc, mức co dãn và pha cửa. Cùng đường chơi có thể cần chỉnh thêm một cú. Lượt phát lại chỉ xác nhận có đường qua. Cần người chơi thử để biết độ khó cảm nhận có tăng đều qua từng phòng hay không.

## Kiểm tra bổ sung

- C22 có [đường bám tường 9 cú](c22.mp4) và [đường dùng trống 6 cú](c22-bank.mp4). Hai đường mở chốt theo thứ tự khác nhau. Lượt thứ hai ghi nhận hai tiếp xúc với trống tròn. C29 có thể mở hai chốt trong một cú lướt.
- C24, C25 và C26 có lượt hạng 5 thu đủ ba sao, không trợ lực ở 30 Hz. Trong log, `stars=7` là ba bit sao cùng sáng. Đường lấy ba sao ở C24 và C25 nhạy góc. Khi phát lại, có lượt hụt vùng lấy sao hoặc trượt đích. Đường qua thường không yêu cầu thu sao.
- Đã thử đi lệch hướng ở cả 10 phòng, khôi phục trạng thái chốt ở C21, C28 và C29, nhận Power ở C21, lưu và gọi về checkpoint ở C22, C24, C25, C26. Kiểm tra ở cửa chương với C20, C31 và thử lại C10, C11. Khung 768 × 1024 đã có lượt qua ở C24, C26 và C30.
- Kiểm tra trên cơ thể 32 hạt cho thấy băng đổi hướng vận tốc tiếp tuyến, lực từ đảo dấu, xoáy trái và phải làm đổi hướng chuyển động, trống đổi hướng theo điểm va. Đồng thời kiểm tra cửa không kẹp đuôi, kính nứt sau va chạm thường và vỡ ngay với đủ lực Power.
- Bộ kiểm tra tiến trình PetCampaign qua 17.527 kiểm tra, gồm vé cũ, trợ lực, sao, XP, thử lại và tiến trình 40 phòng.

## Điểm nên đánh giá khi cầm máy

- **C24** · Một cú dọc vách sau khi bơi có thể đưa COghe quá cao, hụt gầm bệ. Thử giảm lực và kiểm tra có nhìn rõ mặt cần bám không.
- **C27** · Cửa dưới và hai cực chạy khác chu kỳ. Nếu chạm khung cửa, đợi nhịp mở kế tiếp và bật ngang lại. Kiểm tra màu và hướng dòng lực có đủ dễ đọc khi đang ngắm không.
- **C29–30** · Chú ý khoảng thở ở đáy, khả năng căn đà ở góc phải và khả năng quay lại đường về sau khi hụt. Nếu bay quá lỗ C29 có thể lướt xuống theo vách. Ba chốt đã mở vẫn giữ trong lượt khi hụt lỗ.

## Chạy lại

Từ thư mục gốc, chạy `bash Tools/Tests/PetCampaign.sh`, `python3 Tools/build-pet-life.py` rồi `bash Tools/Tests/PetPlayer.sh storm`. Bộ bằng chứng này tổng hợp các lượt chạy riêng của Unity Player, gồm cả kiểm thử không dựng hình và video dựng hình thực. `runs.tsv` chỉ liệt kê các lượt thành công đã đối chiếu. Các trường hợp hụt khi lặp lại được ghi ở trên. Các video không có âm thanh, ghi từ Unity trên Mac.
