# C49 · Undertow Express · Hai nhịp dưới nước

## 1. Định danh và phạm vi

Pet Life · Tempo Lab · Codex · 23/12/2026 · `coghe.pet.c49` · `Assets/Playable/COgheSlimeS149.unity` · `Room49.asset`. [Luật chương](../README.md) · [Bố cục](../../../../../Studies/PetLife/Assets/Editor/TempoPlan.cs) · [Kiểm thử](../../../../Verification/PetTempo/README.md).

## 2. Mục tiêu

C48 thưởng cho cú phóng xuyên hai cửa cùng lúc. Ở đây, nước hãm đà, phải nghĩ đến điểm dừng để thở. Thử đặt mình ở rìa trái dòng trồi và đón gió đang quét trước khi vành hồng đi qua. Đến sát trần, góc bật ngang quyết định có rơi trúng lỗ bên trái.

## 3. Không gian

![Sơ đồ từ bản Unity](room.svg)

Khung 3.040 × 2.170 mm. Mặt nước cao 461 mm. Bắt đầu trên bệ phải ở (2852,622), lỗ E ở (0,1718). Bảng dưới mô tả một đường đã đi trong [video trên Mac](../../../../Verification/PetTempo/c49.mp4).

## 4. Đường đi và phục hồi

| Mốc | Thao tác | Khi hụt |
| --- | --- | --- |
| A (2772,580) | Bật sang trái, áp vách cạnh cửa rồi bật ngược sang phải để bám bụng bệ xuất phát. | Trở lên từ đáy khi cửa bên phải khép. |
| B (1886,0) | Lặn xuống sàn. Chờ thời điểm cửa nhấc, phóng sát đáy theo dòng rồi chỉnh ngắn vào chốt. | Lấy hơi ở vòm bên phải hoặc ngay trên B. |
| C (0,464) | Bật sang trái qua cửa thứ hai. Ép thân qua khe dưới tấm tím, từ vòm khí bật chếch lên mép nước bên trái. | Tránh cá, dùng vòm ở x=804 trước khi nhắm lại. |
| E | Từ C bơi lại ra ngoài ở góc thấp. Bật lên khi gió sắp quét qua. Từ trần, phóng ngang sang trái và để trọng lực kéo thân xuống lỗ. | Nếu chạm bệ trái, kích hoạt mốc R rồi lấy lại góc trên vách. |

## 5. Cơ quan và trạng thái

Cửa x=2254 và x=1344 mở hết trong 0,45 giây, lệch nhau 0,38 giây. Tấm tím tại x=1027 chừa 61 mm sát đáy. Đĩa xanh ở x=1701 đổi độ cao từ 432 đến 1.724 mm. Gió chạy từ x=323 tới 927, rộng 354 mm. Đĩa hồng có quỹ đạo 303 × 155 mm tính theo bán trục. Chốt sáng độc lập và giữ trạng thái trong lượt.

## 6. Hình ảnh và âm thanh

Quan sát đường nước hướng trái, vòm khí trên chốt B, vệt quạt chuyển hướng dưới quỹ đạo hồng và đèn cửa. Hạn chế hiệu ứng phủ lên miệng khe. Rà âm thanh đĩa nảy và tiếng ngoi lên khi thử điện thoại.

## 7. Độ khó và thưởng

P và O nằm hai phía điểm xuất phát. H ở bệ cao bên kia cửa phải. Laser ở đáy trái, cá tuần tra bên khe. Ba sao nằm ở cửa ngập nước, sát sàn dưới vách trơn và gần đường đĩa quay. Thưởng lần đầu 18.210 XP, chơi lại 6.070 XP. Đủ ba sao thêm 3 Drops.

## 8. Thử và hồi quy

[Chuỗi thao tác](../../../../../Studies/PetLife/Assets/World/FreeReplay.cs) dùng 11 cú. Thử lại sau chốt A, để hụt nhịp cửa trái, chạm mặt dưới của đĩa quay, nghỉ dưới nước khi còn rất ít oxy và tắt ứng dụng sau một chốt. Xem [số liệu đã chạy](../../../../Verification/PetTempo/README.md) để phân biệt các trường hợp còn phải thử tay.

## 9. Hiệu năng

Đo trên máy thật khi đĩa trượt cắt luồng nước, thân đi qua mặt nước và quạt nằm sát đĩa hồng. Theo dõi CPU vật lý, GC, thời gian dựng mặt nước và khung hình chậm theo [quy trình](../../../../COGHE_MOBILE_PERFORMANCE.md).

## 10. Tích hợp

Vị trí lưu 1/48. Sau C48 cần E7, tổng tập 610, đủ 6 năng lượng và 25 độ no. Lưu sao cao nhất, mở C50, kiểm tra cùng vé sau khi nạp lại. Bản thử Campaign Lab có thể vào trực tiếp.
