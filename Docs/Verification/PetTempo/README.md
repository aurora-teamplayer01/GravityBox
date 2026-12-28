# Pet Life · Kiểm tra chương Tempo Lab C41–50

23/12/2026 · Unity 6000.3.19f1 trên macOS · [Xem mười lượt chơi](review.html) · [Video tổng hợp 33,5 giây](highlights.mp4) · [Thiết kế và bản đồ](../../LevelDesign/COghe/PetTempo/README.md) · [Dữ liệu từng lượt](runs.tsv)

## Cùng góc, cùng lực, thả ở hai thời điểm

[Video so sánh 12,6 giây](timing.mp4) ghép ba cặp cú phóng, phát chậm một nửa. Cả hai bên đều dùng thao tác kéo thả tự động trong Unity Player, không kích hoạt booster. Trong mỗi cặp, vị trí khi buông tay chênh tối đa 4 mm theo từng trục. Thời gian tính từ đầu lượt, lấy ở dòng `SLIME LAUNCH`. Đây là hai ví dụ thả tay trong mỗi phòng. Chúng không xác định giới hạn sớm nhất hoặc muộn nhất có thể qua cửa.

| Phòng | Cú | Góc và vận tốc | Đúng nhịp | Lệch nhịp |
| --- | ---: | --- | --- | --- |
| [42](timing.mp4#t=0) | 7 | 90° · 2,72 m/s | 8,93 s · Lên sát trần giữa hai đĩa | 7,67 s · Bật ngược xuống sàn |
| [48](timing.mp4#t=4.2) | 3 | 0° · 3,40 m/s | 3,83 s · Xuyên hai cửa tới vách phải | 5,37 s · Dừng trước cửa đầu |
| [50](timing.mp4#t=8.4) | 10 | 98° · 3,40 m/s | 13,30 s · Vượt mặt nước và ra lỗ trần | 14,43 s · Rơi về đáy khi cả ba chốt vẫn sáng |

Trong tệp TSV, ba lượt có hậu tố `_off` chủ động dừng chuỗi điều khiển sau cú lệch nhịp nên báo `replay ended before exit`. Người chơi vẫn có thể bật tiếp khi bám lại. Các lượt `_equal` tiếp tục tới chiến thắng.

<a id="booster"></a>

## Phạm vi nhận booster · 24/12/2026

Trong Campaign, bán kính kiểm tra dọc đường bay ở C03–10 tăng từ 40 lên 70 mm. Từ C11 đến C50, vùng nhận trên bệ rộng thêm tối đa 55 mm mỗi bên. [Khoảng cách giữa các bệ](../../LevelDesign/COghe/PetTempo/README.md) quyết định phần có thể mở rộng. Hai hạt vẫn phải chạm mặt trên. Cờ hồi giữ nguyên đích đến.

Trên macOS, thực hiện lại 12 cú bật ở C41 từ cùng điểm, cùng vận tốc đầu và đối chiếu tọa độ đáp với bản ngày 23/12. Đếm lượt nhận Power ở cú đầu, từ lúc rời sàn đến khi bám lại. Kết quả tăng từ **7 lên 9 trên 12 cú**. Đây là các cú thử chọn sẵn để kiểm tra ranh giới, không đại diện cho tỷ lệ nhặt của người chơi.

| Cú đầu | Tâm thân sau khi đáp, tính từ vách trái | Trước | Sau |
| --- | ---: | --- | --- |
| 80° · 10% | 205 mm | Trượt mép trái | Nhận Power |
| 45° · 30% | 474 mm | Trượt mép phải | Nhận Power |
| 90° · 25% | 148 mm | Không nhận | Không nhận |
| 45° · 35% | 519 mm | Bay quá bệ | Bay quá bệ |

Bốn ca kiểm tra mép được giữ trong `bash Tools/Tests/PetPlayer.sh boosters`. Cũng đã kiểm tra khiên, laser, oxy, quay về cờ và tải lại vé ở 16 ca. Trong Ad Lab, 18 ca nâng cấp đạt yêu cầu, bao gồm 10 bệ Power của chương này. Sau khoảng 3 giây đứng yên an toàn mới có lời mời, video chỉ mở khi được chọn. Bản Campaign Lab dùng booster cơ bản miễn phí.

Đã chạy lại và về đích ở cả 48 phòng có booster, từ C03 đến C50, trên Unity Player macOS. Ở C50, đường giải lấy sức mạnh ở cú thứ hai và oxy ở cú thứ ba. [Kết quả các lượt chạy và so sánh 12 cú bật](booster.tsv).

## Đường giải

Ba cột đầu đếm số cú kéo trong một đường giải, không phải số thao tác tối thiểu. Cột 30 Hz tắt booster. Cột 60 Hz cho phép nhận booster. Cột 3∶4 chạy cửa sổ dọc 768 × 1024 ở 30 Hz không booster. Camera theo thân và giữ khi ngắm. Cả ba lượt của từng phòng đều qua đủ chốt và thoát trọn cơ thể. Vị trí, góc và nhịp thả có thể dẫn tới đường khác.

| Phòng | 30 Hz | 60 Hz | 3∶4 | Chốt | Hạt thoát |
| --- | ---: | ---: | ---: | ---: | ---: |
| [C41](review.html#c41) | 9 | 9 | 9 | 3/3 | 32/32 |
| [C42](review.html#c42) | 10 | 10 | 10 | 3/3 | 32/32 |
| [C43](review.html#c43) | 10 | 10 | 10 | 3/3 | 32/32 |
| [C44](review.html#c44) | 11 | 11 | 11 | 3/3 | 32/32 |
| [C45](review.html#c45) | 10 | 11 | 10 | 3/3 | 32/32 |
| [C46](review.html#c46) | 11 | 11 | 11 | 3/3 | 32/32 |
| [C47](review.html#c47) | 8 | 8 | 8 | 3/3 | 32/32 |
| [C48](review.html#c48) | 13 | 13 | 13 | 3/3 | 32/32 |
| [C49](review.html#c49) | 11 | 11 | 11 | 3/3 | 32/32 |
| [C50](review.html#c50) | 10 | 10 | 10 | 3/3 | 32/32 |

Bài thử gửi thao tác cho bộ điều khiển. Phần chơi tự tính va chạm và xác nhận thắng. `mask=7` nghĩa là đã chạm ba chốt. `stars` thể hiện từng sao bằng bit, khác với số chốt. Đường giải chứng minh có thể về đích, chưa chứng minh nhặt đủ ba sao trong cùng một lượt ở mọi phòng.

## Kiểm tra bổ sung

- Kiểm tra hình học của mười phòng khi dựng cảnh. Cả 32 hạt đều có chỗ ở điểm xuất phát. Khoảng hở nhỏ nhất của các phép kiểm tra quỹ đạo là 121 mm và của vành thoát là 71,5 mm.
- Kiểm tra đĩa chạy thẳng, quỹ đạo elip, hướng gió quét, thời gian mở và việc dừng cửa trước khi kẹp thân. Chạy hai lượt di chuyển tự do ở mỗi phòng, thử tạm dừng và quay lại. Kiểm tra tải lại trạng thái chốt riêng ở C41, C44, C47, C49, C50.
- Kiểm tra đề nghị xem video demo lấy Power ở cả mười phòng. Sau 91 khung hình đứng trên bệ, đề nghị xuất hiện và video vẫn đợi người chơi chọn xem.
- Chạy lại đường giải C10–40. Kiểm tra thưởng, tiến trình, lưu cũ, luật quảng cáo thử nghiệm và các bài tập ngoài Glass House. Bảng TSV chứa dấu mốc của các lần chạy.
- C46 từng giữ lại một phần thân khi lướt sát miệng thoát. Đã sửa lực kéo phần thân còn nối với các hạt đi qua miệng lỗ. Kiểm tra sáu góc từ 121° đến 132,7° ở hai nhịp chạy, cho phép bật tiếp nếu cú đầu trượt. Cả 12 lượt ra đủ 32 hạt.
- Ở C43, sau khi nảy từ lò xo, vị trí bám thay đổi nhẹ khiến cú kéo thử cố định đôi khi hụt. Đã cho bộ thử ngắm theo vị trí thực và kiểm tra lại cả khung dọc lẫn máy tính bảng.

## Chơi thử và tái hiện

Mở `Builds/COghePetLife/COghe - Campaign Lab.command`, vào Campaign và chuyển chương bằng nút góc trên phải tới 41–50. Hồ sơ E4 tạm mở cả 50 phòng. Thoát ứng dụng để kết thúc phiên. Người chơi thông thường mở chương theo điều kiện trong [bảng thiết kế](../../LevelDesign/COghe/PetTempo/README.md).

Từ gốc repo, chạy `bash Tools/Tests/PetCampaign.sh`, `python3 Tools/build-pet-life.py` rồi `bash Tools/Tests/PetPlayer.sh tempo` để chạy bộ kiểm tra chính. Các lượt quay so sánh, sáu góc sát miệng C46 và hồi quy toàn bộ C10–40 là thử nghiệm bổ sung.

Video lấy từ macOS, không thu âm. Tần số mô phỏng 30 và 60 Hz dùng kiểm tra điều khiển. Chưa đo FPS, độ trễ chạm hoặc tỉ lệ thắng của người chơi trên iPhone. Khi chơi tay, cần để ý khả năng đọc hướng quạt ở C44, chỗ bám giữa hai cửa ở C48 và thời gian lấy hơi trước cú cuối C50.
