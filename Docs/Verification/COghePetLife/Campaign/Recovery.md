# Gỡ hạt mắc ở cạnh kính trong Campaign

**19/12/2026 · Pet Life · Unity 6000.3.19f1 trên macOS**

## Tái hiện

Trong C08, bật sang phải 75° ở mức 90%, sang trái 105° ở mức 80%, sau đó bật chếch xuống −20° với 10% lực từ bục cao 35 cm. Lỗi phụ thuộc thời điểm thả. Trong một lượt thả ở giây 3,80, hạt số 7 vẫn trên bục, 31 hạt ở dưới. Hạt số 7 cách tâm khoảng 8 cm. Thân bị giữ bằng các liên kết đàn hồi trong khi chỉ một hạt đủ điều kiện bám. Ở góc sắc, hạt có thể chạm đồng thời hai mặt kính nhưng hình chiếu tâm lại nằm ngoài cả hai mặt. Đã quan sát tốc độ tức thời của riêng hạt ở góc vượt 12 m/s.

## Quy tắc phục hồi

- Giữ nguyên 32 hạt, hướng kéo và lực bật. Khi thân gần như đứng yên còn hạt nằm phía bên kia một mặt chắn, bộ điều khiển kiểm tra đường trượt ra mép. Chỉ tác động theo tiếp tuyến, ngang hoặc xuống, tối đa 0,65 giây mỗi đợt. Hạt phải đi vòng mép bằng va chạm vật lý thật.
- Nếu một hạt ở xa thân, kẹt đúng góc và mất cả hai điểm tựa, giảm dao động của riêng hạt đó. Nếu thân đã nằm yên một giây và vẫn tiếp xúc sát bề mặt, cho phép kéo lại dù số hạt bám dao động.
- Một lần thả đã hợp lệ được giữ đến bước vật lý kế tiếp khi thân vẫn đang chạm bề mặt tại chỗ. Không cấp cú bật khi đang bay. Không thay đổi điều kiện công tắc, cửa, năng lượng hoặc thưởng.
- Thay đổi chỉ áp dụng cho Pet Life. Trình build đặt [phần phục hồi](../../../../Studies/PetLife/Slime/PetSlimeRecovery.cs) vào cùng assembly với Slime trong bản dựng riêng.

## Kiểm chứng

`bash Tools/Tests/PetPlayer.sh recovery` chạy bảy kịch bản sau khi build bằng `python3 Tools/build-pet-life.py`. [Bài kiểm thử](../../../../Studies/PetLife/Assets/LifeRecoveryProof.cs) dùng hồ sơ tạm, đặt tư thế bị kẹt đúng một lần ở đầu phòng rồi để Unity tự mô phỏng. Trong lúc gỡ, bộ kiểm thử theo dõi đủ 32 hạt, kiểm tra cửa vẫn khóa, chưa tốn năng lượng và không có tâm hạt lọt vào khối cản được thử tại các khung mẫu. Sau khi gỡ, người chơi giả lập kéo thả qua đúng đường nhận chạm. Một lượt đạt cần thân thu gọn, bám bằng ít nhất hai hạt, bật được và đi hơn 4,5 cm.

Hai lượt độc lập trên Unity macOS, lấy thời gian từ lúc đặt tư thế đến khi thân thu gọn và bám ổn định 0,16 giây. Tất cả số đo là giây mô phỏng. Bản đối chiếu sử dụng cùng kịch bản và điều khiển ban đầu, chưa thêm phần gỡ kẹt.

| Phòng và tình huống | Trước sửa | Lần 1 | Lần 2 |
|---|---:|---:|---:|
| C08 · một hạt trên, thân dưới bục | Kẹt quá 3,5 giây | 0,800 | 0,800 |
| C08 · hai hạt trên bục | Kẹt quá 3,5 giây | 1,700 | 1,700 |
| C08 · bốn hạt trên bục | Kẹt quá 3,5 giây | 0,833 | 0,833 |
| C08 · mép gần bị tường chặn | Kẹt quá 3,5 giây | 1,000 | 1,000 |
| C08 · thân bám trên, một hạt mắc dưới | Kẹt quá 3,5 giây | 0,750 | 0,750 |
| C08 · một hạt vướng cạnh ngoài | Kẹt quá 3,5 giây | 0,833 | 0,833 |
| C10 · góc cột gần bệ bật | 1,033 | 1,033 | 1,033 |

C10 là ca đối chứng. Vị trí đặt thử ở cột không tái hiện được lỗi kẹt kéo dài của lượt chơi cũ.

Các phòng cũng được chơi từ điểm xuất phát thật bằng kịch bản `controls-slime` riêng. Mỗi lượt kích hoạt đệm đầu, bấm thử lại qua HUD, sau đó mở đủ mạch và thoát bằng toàn bộ 32 hạt trong cùng lượt đã trả năng lượng. Bài này không đặt lại vị trí hạt thủ công.

| Phòng | Nhịp gửi cử chỉ | Số lần bật sau khi thử lại | Số đệm |
|---|---:|---:|---:|
| C08 | 60 Hz | 11 | 9 |
| C08 | 30 Hz | 11 | 9 |
| C10 | 60 Hz | 14 | 6 |
| C10 | 30 Hz | 14 | 6 |

Các lượt chạy trên dùng bản Unity riêng của Pet Life cho C01–C10, chạy không dựng hình. Kết quả mô tả đường đã thử và các khung đã quan sát trên Mac. Không dùng chúng làm số đo tốc độ khung hình trên điện thoại hoặc cam kết cho mọi góc kéo. Để kiểm tra lại trên bản hiện hành, chạy thêm `bash Tools/Tests/PetPlayer.sh campaign-controls`.

### Trường hợp sàn trơn ở Spring Room và Bank & Slide

Ở C04 ghi nhận cả 32 hạt chạm sàn, không hạt nào bám. Bán kính thân khoảng 45–48 mm và vận tốc ngang giảm từ 118 xuống 40 mm/s. Đây là một lượt trượt dài. Trước điều chỉnh, lượt thử phải chờ hơn 3,5 giây từ lúc bắt đầu tìm điểm tựa kế tiếp.

Sau khi thân trượt chậm trên sàn liên tục 0,5 giây, có thể đạp sàn để bật tiếp. Cần ít nhất hai hạt thực sự chạm mặt hướng lên, tốc độ dưới 180 mm/s và tốc độ dọc dưới 45 mm/s. Điều kiện mất ngay khi rời mặt sàn. Thao tác này không tạo lực bám hay phanh. Vẫn giữ điều kiện thoát kẹt cũ khi nằm yên.

Thử lại bằng `bash Tools/Tests/PetPlayer.sh wander`. Bài thử C03 đợi tiếp xúc ổn định trên đệm nảy. Phòng làm quen có thể mở cửa hợp lệ trong lúc đi tự do. Kiểm tra cánh cửa khớp đủ chốt và vẫn chưa có hạt thoát, sau đó thử lượt kế tiếp. Xem [nhật ký](../FloodLab/checks.txt).

### Nhả tay sát mép

Ở một lần thử C08 không xuất hình, trong khi giữ tay ngắm, số hạt bám giảm từ 2 xuống 0 ngay khung hình trước khi thả. Bé vẫn có 13 điểm tựa và dịch khoảng 3 mm. Cho phép giữ cú kéo đó thêm tối đa 45 ms tính từ lần bám cuối nếu còn ít nhất hai điểm tựa và tâm chưa dịch quá bán kính một hạt. Không giữ sang cú kéo khác. Mất điểm tựa, tách khỏi bề mặt, hủy hoặc Reset sẽ mất hiệu lực. Đã thử lại đủ 7 tình huống trong cả hai chế độ.
