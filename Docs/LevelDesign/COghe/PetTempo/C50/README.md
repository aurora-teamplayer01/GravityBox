# C50 · Midnight Run · Từ đáy nước lên trần

## 1. Định danh và phạm vi

Pet Life · Tempo Lab · Codex · 23/12/2026 · `coghe.pet.c50` · `Assets/Playable/COgheSlimeS150.unity` · `Room50.asset`. [Quy tắc chương](../README.md) · [Bố cục](../../../../../Studies/PetLife/Assets/Editor/TempoPlan.cs) · [Biên bản kiểm thử](../../../../Verification/PetTempo/README.md).

## 2. Mục tiêu trải nghiệm

Phòng cuối lần lượt kiểm tra đà trượt, cách tìm đường sau một cú rơi và khả năng đổi môi trường nước sang không khí. Cú cuối từ đáy lên trần là phần thưởng cho việc đọc đúng nhịp. Quan sát đĩa xanh và luồng quét trước khi quyết định bật bên nào của dòng trồi.

## 3. Không gian

![Ba khoang và vị trí cửa của C50](room.svg)

Hộp 3.280 × 2.310 mm, mặt nước cao 416 mm. Vào trên bệ trái tại (183,706), lỗ thoát trên trần tại (2675,2310). Giữa các khoang có đường trên băng và đường luồn dưới nước. Camera theo thân, giữ nguyên khi kéo.

## 4. Một đường qua phòng

| Mốc | Thao tác | Nếu lỡ nhịp |
| --- | --- | --- |
| A (0,1166) | Bật ngược lên trái. Từ chốt tường, thả xuống bệ lấy đà rồi phóng ngang sang phải. | Rơi xuống nước có thể lách qua khe cao 64 mm và theo dòng trồi ở x=1204. |
| B (1571,1210) | Từ đáy khoang giữa, né tấm tím và đặt thân dưới bụng bệ. Dùng dòng nước ở x=1559 nối với tia gió để bật lên lấy B. | Hai luồng nâng giúp quay lại phía cửa cũ hoặc thử chốt lần nữa. |
| C (3280,463) | Chúi xuống phải, canh cửa nước, bơi sát sàn rồi chếch lên bám vách phải ngay cạnh mặt nước. | Canh từ vòm khí trước cửa. Có vòm khác sau cửa để thử lại và tránh cá. |
| E trên trần | Từ C chúc xuống trái vào dòng trồi. Bật gần thẳng đứng hơi lệch trái khi quạt sắp quét qua. Lực trong nước nối với gió đưa cả thân xuyên cửa trần. | Nếu bị chặn, quan sát hướng quạt lần nữa. Mốc hồi ở bệ phải cho phép quay về sau khi kích hoạt. |

[Xem một lượt 10 cú](../../../../Verification/PetTempo/c50.mp4) · [So cú cuối đúng và lệch nhịp](../../../../Verification/PetTempo/timing.mp4#t=8.4)

## 5. Cơ quan và trạng thái

Ba cửa cùng chu kỳ 2,5 giây. Cửa băng chuyền x=1008 mở hết 0,40 giây. Cửa nước x=2106 trễ 0,51 giây, mở hết 0,39 giây. Cửa trên y=1520 sớm 0,23 giây, mở hết 0,36 giây. Thanh trượt chỉ ngăn thân đi qua khe. Lỗ cuối chỉ mở sau khi chạm đủ ba chốt độc lập.

Phần giữa có quỹ đạo hồng, kính trơn chừa 57 mm và ray ngang. Phần phải có đĩa chạy dọc, quạt quét giữa x=2629 và x=3031, vách nảy xiên trên cửa. Cả ba cửa đều có khoảng dừng nếu các hạt còn nằm trong đường khép.

## 6. Hình ảnh và âm thanh

Đọc màu và hướng đĩa cùng vệt quạt từ đáy nước. Hai vạch laser trên bệ cao tách khỏi điểm cất cánh. Xem lại tín hiệu đèn khi COghe che tâm cửa và kiểm tra tiếng bật qua mặt nước trên máy thật.

## 7. Độ khó và thưởng

P và O trên bệ đầu, H ở bệ giữa, R ở bệ phải. Cá tuần tra hai vùng nước. Ba sao ở khe trên băng, khe dưới tấm trơn và đường bay xuyên cửa trần. Thưởng lần đầu 20.943 XP, chơi lại 6.981 XP. Đủ ba sao thêm 3 Drops. Cú phóng cuối yêu cầu chọn đồng thời vị trí, góc và thời điểm.

## 8. Chơi thử và hồi quy

Đối chiếu [bản ghi](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) với video. Kiểm tra thứ tự khác, đi khe sát đáy, bị rơi sau khi mở hết chốt, bám vào mép cửa đang khép, lưu rồi trở lại ở mốc hồi. Xem các trường hợp đã có bằng chứng trong biên bản chương.

## 9. Hiệu năng

Ghi chi phí mô phỏng hạt, khung chậm, GC và thời gian vẽ khi quạt, đĩa, vòm khí và cá cùng xuất hiện theo [quy trình thiết bị](../../../../COGHE_MOBILE_PERFORMANCE.md). Chưa đo chi phí trên điện thoại trong lượt này.

## 10. Tích hợp và nghiệm thu

Vị trí lưu 1/49. Sau C49 cần E7 và tổng tập 610. Dùng vé đang chơi khi thử lại. Lưu sao và thành tích ở hồ sơ v20. Xác nhận không truy cập phòng 51 hoặc trả thưởng lần đầu hai lần khi lặp lại chương. Dùng Campaign Lab để vào thẳng C50 với hồ sơ thử.
