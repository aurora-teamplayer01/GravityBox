# Kho hình dạng · Cơ quan trong bản chơi C21–30

**Phạm vi** · Pet Life, 22/12/2026. [Hồ sơ thiết kế PF1](README.md) lưu ý tưởng và sơ đồ gốc. [Bố trí Unity](../../../../Studies/PetLife/Assets/Editor/FoundryLayout.cs) quy định kích thước, vị trí và thứ tự các bệ. Xem [bốn cú bật cuối và mực nước](TIDES.md) cùng [các trợ lực hiện hành](EARLY.md). Số chốt dưới đây đếm bệ phải chạm trên một tuyến. Một chốt có thể cần nhiều cú bật.

## Người chơi tác động lên cơ quan thế nào?

- Vẫn kéo ngược rồi thả khi COghe đang bám. [GlassCircuit](../../../../Studies/PetLife/Assets/GlassCircuit.cs) kiểm tra tâm thân ở gần mặt bệ và tối thiểu hai hạt tựa đúng hướng, cùng chạm trong bề rộng cảm biến. Cơ quan đợi toa dừng trước khi nhận chốt kế. Nhặt trợ lực không tăng số chốt.
- [Xưởng in](../../../../Studies/PetLife/Assets/Foundry.cs) giữ một dấu. Đĩa khớp ổ tròn, nêm khớp rãnh và chìa khớp ổ chìa hoặc ổ mắt. Ổ đúng nhận dấu rồi xóa. [Hình trên bệ và huy hiệu trên đầu](../../../../Studies/PetLife/Assets/World/FoundryArt.cs) dùng cùng hình học và màu. Thân vẫn dùng 32 hạt, khối lượng và va chạm ban đầu.
- Khi tới điểm rẽ, hai bệ cùng thứ tự cho phép chọn hướng. Chạm bệ đầu của một nhánh sẽ khóa các chốt giữa của nhánh kia để tránh ghép nửa lời giải. Trước khi tì bệ hợp dòng, trở lại bệ chia đường để chọn lại. Dấu được khôi phục theo bệ trước ngã rẽ. Sao và trợ lực đã dùng vẫn giữ nguyên.
- [Buồng thí nghiệm](../../../../Studies/PetLife/Assets/TankChamber.cs) dùng đồng hồ bước vật lý. Bệ hổ phách có thời gian bám 2,8–4,2 giây tùy sức mạnh. Kính trần ngoài bệ vẫn bám. Bệ laser có đồng hồ riêng 3 giây kể từ lúc đáp. Nếu vẫn trên bệ khi tia bắn, mất một lượt khiên. Hết khiên mà trúng tia thì phải thử lại.
- Chổi quét 1 giây trong chu kỳ 3,5 giây. Nếu đáp đúng lúc quét, đứng lại trên bệ 0,6 giây để in lại. Bật đi quá sớm rồi dừng ngoài tầm máy sẽ được đưa về bệ chổi sau 1,2 giây đứng yên. Ổ mắt mở 2,2 giây, báo khép 0,7 giây, khép 1 giây. Đáp lúc mắt khép có thể chờ đến lúc mở.
- Quạt nghỉ 2 giây, gồm 0,7 giây báo trước, thổi 1,4 giây. Hai vòi liên tiếp lệch nhau 1,7 giây. Gió ngang tối đa 2,2 m/s². Tia hơi trợ lực lên tới 13 m/s² khi thân đi lên và nhả khi rơi để vẫn đáp được. Luồng chạy ở đoạn người chơi đang vượt. Đồng hồ nhiệt tích khi tâm thân ở trong vùng đang thổi. Chạm hốc mát để xả nhiệt. Quá nhiệt đưa cả thân về hốc đã qua hoặc bệ nghỉ trước đó, giữ chốt.
- Chỉ C23, C29 và C30 có nước ở chương này. Nước dâng đến giới hạn sau khi bật đúng chốt. Khi ở dưới nước chỉ tính oxy, bình oxy giảm một nửa tốc độ hao. Cá cắn trừ một lượt khiên. Ngạt hoặc bị cắn lúc hết khiên thì dừng và chờ Retry.
- Các phòng đều có tăng lực bật, khiên và mốc quay lại. Nhặt Power cho phép kéo vượt mốc 100% đến 150%. [Giữ nút quay lại](../../../../Studies/PetLife/Assets/LifeRecall.cs) hai giây để về bệ đã kích hoạt. Nguy cơ vẫn chạy trong lúc giữ. Khi bay về, COghe giữ các chốt vừa mở và số lượt khiên còn lại.

## Tuyến và điểm thử bằng tay

| Phòng | Chốt | Tình huống cần kiểm tra |
| --- | ---: | --- |
| [C21](C21/README.md) | 27 | In chìa, qua ổ hoặc hai đĩa thấp. Quay về bệ 85 giữa hai đĩa để đổi nhánh. |
| [C22](C22/README.md) | 28 | So sánh rãnh nêm và đường kiện trên. Sau khi hội tụ, thử thoát qua sàn khi chốt cuối còn tắt. |
| [C23](C23/README.md) | 29 | Giữ chìa khi lặn. Sáng tạo 11 đi đường phao chính, 12 có thể thử khuôn phao phụ. |
| [C24](C24/README.md) | 30 | Dùng đĩa, nêm rồi chìa. Thử in lại ở chổi đầu, canh chổi sau rút. |
| [C25](C25/README.md) | 32 | Canh mi mở hoặc theo đường cân tải. Kiểm tra đồng hồ bám độc lập với laser ở P29. |
| [C26](C26/README.md) | 33 | Đợi đủ nhịp ở quạt rồi xả nhiệt ở hốc. Thử một lượt không kích hoạt khiên. |
| [C27](C27/README.md) | 34 | Bật lên khi có hơi, thử rơi xuống cùng cột để kiểm tra có thể đáp lại. |
| [C28](C28/README.md) | 35 | In nêm, đổi sang chìa, canh chổi rồi qua hai quạt lệch pha. |
| [C29](C29/README.md) | 36 | Đi qua khoang nước rồi qua khoang khô. Kiểm tra không cộng cả oxy và nhiệt ở cửa ngăn. |
| [C30](C30/README.md) | 38 | Lặn hoặc qua xưởng in, đổi đường từ bệ 94 trước khi hội tụ. Sau khi chạm j4, thử tiếp tục từ bệ chung rồi đi lên cửa mái. |

## Những khác biệt so với bản vẽ

1. Bản chơi dùng chuỗi chốt vật lý có ngã rẽ. Bệ nghỉ nằm trong chuỗi. Bản vẽ PF1 cho phép bỏ qua nhiều bệ nghỉ nếu đủ lực. Các nhánh trong bản chơi có cùng số chốt với đoạn tương ứng trên đường chính.
2. Dấu in đang là trạng thái cơ quan kèm huy hiệu. Chưa biến dạng khối hạt theo mặt răng, chưa yêu cầu góc chìa riêng. Chổi xét nhịp khi bệ nhận thân. Bệ chổi kiêm máy in lại. Mi mắt chờ mở thay cho bật ngược. Nhánh phao phụ dùng bệ thay thế.
3. Các kiện, toa, bàn nâng dùng bệ trượt theo hành trình đã dựng. Đường kiện phụ là các bệ có biểu tượng. C29 dùng hai vị trí kiện nối tiếp. Chưa mô phỏng cùng một kiện tự do chạy xuyên hai khoang, toa liên tục của C28, hoặc ròng rọc dây có lực căng. Biểu tượng lược và dốc trên bệ không tự sinh thêm răng cứng hay mặt trượt.
4. Lưu mốc an toàn dùng trường AirStop hiện có. Sau khi mở lại, vị trí toa và dấu được dựng từ chuỗi đến mốc. Một lần chạm nhánh phụ không ghi đè mốc thở của nhánh chính tại cùng chỉ số. Trong nhánh phụ sẽ tiếp tục từ mốc an toàn trước nhánh. Sau khi hội tụ, tải lại giữ chốt chung và có thể hiện đèn của tuyến chính. Chưa ghi lịch sử chọn nhánh vào hồ sơ.

## Phạm vi đã kiểm tra

Biên dịch các tệp C# runtime Pet Life bằng trình biên dịch độc lập với các thư viện tham chiếu của dự án. Bài thử logic tạm lấy danh sách bệ từ bố trí Unity, chạy **15 tuyến, 476 lần chuyển chốt hợp lệ** qua hàm nhận chốt. Các kiểm tra âm gồm trộn hai nhánh, điều kiện Sáng tạo dưới 12, mi khép, mất dấu khi thiếu nhựa. Kiểm tra thêm ranh giới phòng có nước và hướng cửa trần, sàn. Bài thử này không tạo GameObject, không mô phỏng tiếp xúc từng hạt và không xác nhận FPS. Cần đối chiếu kết quả Unity cho đường bật, camera, đi lạc, hồi phục và tải lại.


[Xem lượt chạy Unity của cả 30 phòng, kiểm tra 32 hạt, hình ảnh và đường rẽ.](../../../Verification/COghePetLife/Foundry/README.md)
