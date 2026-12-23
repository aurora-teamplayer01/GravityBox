# C37 · Reverse Flow

[Magnet Lab](../README.md) · [Quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Luật hiện hành](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

## 1. Định danh, phạm vi và trạng thái

Pet Life · Campaign 37/40 · ID lưu 37 · `COgheSlimeS137.unity` và `Room37.asset` do [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo. [MagnetLayout](../../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs) cung cấp hình học cho [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Codex · 22/12/2026 · `PM1-a4ddfa207a`. Phạm vi được giao gồm C31–40, giữ kéo thả, vật lý và trợ lực đã có. Đây là phương án mới trong phạm vi đó.

| Mốc | Điều kiện | Bằng chứng |
|---|---|---|
| Thiết kế | Mục tiêu, đường đi, kích thước | [Sơ đồ](route.svg) và các bảng dưới |
| Prototype | Thắng bằng thao tác thật, thử hụt | [Nhật ký kiểm chứng](../../../../Verification/PetMagnet/README.md) |
| Hoàn thiện | Đọc rõ góc máy, lực và chạm | Chưa kiểm chứng trên điện thoại |
| Nghiệm thu | Hồi quy, lưu và thiết bị | Đối chiếu nhật ký. Mục thiếu số liệu vẫn chưa kiểm chứng |

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Luyện tập · Chia quãng lặn khi dòng mạnh hơn.** Dải nước kéo dài đến M16 và đầy nhanh hơn phòng trước. M08 là nơi lấy hơi trước dòng chảy, còn M11 là điểm hồi sau khi vượt dòng.

Sau C36, yêu cầu level ≥ 3, E6 trở lên, tổng tập ≥ 390, đã xong hướng dẫn, đang thức, không kiệt sức, no ≥ 25 và năng lượng ≥ 6. Đây là điều kiện tiến trình Pet Life. Thiết kế cho lực cơ bản sau khi mở, không đòi mua, buff, trợ lực hay xem video. Chỉ giải thích lực của chốt đang sáng. Giữ nguyên thao tác kéo rồi thả. Mở đường tới [C38](../C38/README.md). Lần đầu +3396 XP, chơi lại +1132 XP. Thành tích sao chỉ tăng, đủ ba sao thêm 3 Drops trong lượt hợp lệ.

## 3. Phác thảo, hình học, camera và thao tác

![C37 · Các lần đáp, cực từ, cơ quan, trợ lực và lỗ thoát](route.svg)

Mặt đứng **9498 × 2760 mm**, gốc dưới trái. Bệ 00 tại (1258, 515), tâm thân cao hơn 47 mm. Lỗ ở tường trái (0, 2322). Đảo chiều tại M23. Nhãn trên sơ đồ phóng to để đọc. Bề rộng trong bảng là mặt đỡ thực. Δx lấy trị tuyệt đối, Δy có dấu, tính từ vị trí sau khi bệ trước dừng.

| Chốt cuối | Tâm mặt bệ (mm) | Rộng (mm) | Δx (mm) | Δy (mm) |
|---|---|---:|---:|---:|
| M42 | 2010, 1910 | 190 | 542 | 110 |
| M43 | 1448, 2080 | 190 | 562 | 170 |
| M44 | 866, 2170 | 190 | 582 | 90 |
| M45 | 264, 2250 | 190 | 602 | 80 |

Cố định hướng hộp, camera chính diện theo thân từ bệ 00. [Chạm và kéo](../../../../../Studies/PetLife/Assets/LifeTrain.cs) trong vùng chơi để ngắm, thả để bật. Kéo ngắn hơn ngưỡng phóng để bỏ lượt ngắm. Chạm nút gọi về thuộc HUD, không phát cú bật. Không chọn mảnh, không cần xoay, không điều khiển trong ống. Trên bệ cố định chỉ mặt trên bám, cạnh và đáy trơn. Kiểm tra riêng mặt đỡ của bệ động. Kiểm tra khoảng trống cho cả thân tại mỗi chỗ đổi hướng, vùng an toàn màn hình dọc, nút phải và viền cửa trên 430×932, 375×667 và 768×1024.

## 4. Lời giải, kết thúc và phục hồi

| Bước | Thao tác | Thay đổi | Dấu hiệu | Khi làm sai |
|---|---|---|---|---|
| 1 | Từ 00 đáp M01, M02 rồi M03 | 0 → 3 chốt | Chốt kế sáng | Bật lại về đúng chốt |
| 2 | Vượt vùng cá M07, lấy hơi ở M08, bật từ M09 qua dòng. Lấy hơi M11 trước vùng cá M12 rồi tìm túi khí M14 và phao M16. | Tiến theo thứ tự số | Mạch sáng theo tiếp xúc | Hạ lại trên bệ chưa ghi |
| 3 | Khớp đĩa M21 vào M23 và quay lại bằng xe M27. Mang nêm từ M31 qua chổi M33 đến M35, canh vạch M38. | Đủ 45 chốt, bệ dừng | Cửa hết chắn | Tìm chốt còn thiếu |
| 4 | Bật cả thân qua lỗ ở tường trái | Trong phòng → thoát | Bảng thắng, sao và XP | Trượt mép thì bật lại |

- **Đường khác.** Không có ngã rẽ. Thử cung cao và cung thấp đến cùng bệ. Không được bỏ chốt.
- **Thử sai.** Thả chậm sau M09 khi nước đã đầy. So sánh hai lượt có và không có bình khí khi qua cá, không đổi lực cơ bản.
- **Rơi hụt.** Ưu tiên bật lại. Nếu neo dưới đích quá 480 mm đủ 1,2 s, kiểm tra cơ chế đón lại ở bệ đã đi qua. Khi rơi dưới cờ đã kích hoạt, giữ nút phải 2 s để trở về M34. Nhả sớm phải hủy thao tác.
- **Thất bại.** Laser sau 3 s khi hết khiên, cạn khí hoặc bị cá bắt. Chờ phản hồi rồi chọn Retry. Không cộng lần thắng. Pause phải dừng đồng hồ, retry hủy lệnh và đặt lại cơ quan. Mở lại từ điểm lưu hợp lệ cần khôi phục vị trí xe và dấu in, không trả thưởng hai lần.
- Chỉ có một cơ thể, không dao, máy Q, chuyển khoang hoặc tách tụ. Chỉ mở cửa cuối khi [GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) ghi đủ tiếp xúc và bệ dừng. Phải đưa toàn thân qua cửa sau khi mở.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| Cơ quan | Vị trí và thông số | Phụ thuộc và cách đặt lại |
|---|---|---|
| Mạch | 00 → M01 → M45 → cửa | Đáp đúng mặt bằng ít nhất hai tiếp xúc. Retry về đầu |
| Chốt lưu | M05, M08, M11, M14, M17, M24, M30, M37, M41 | Lưu khi đáp đúng. Không kích hoạt lại phần thưởng khi tải |
| Cơ quan | M03 bật mạch · M16 phao nổi · M18 bám có hạn · M21 in đĩa · M23 ổ đĩa · M31 in nêm · M33 chổi quét · M35 rãnh nêm · M38 bám có hạn | Dấu in phải khớp ổ. Hết vạch bám sẽ bật khỏi bệ |
| Bệ động | M16 phao nổi (+0, +125) · M27 xe trượt (-106, +0) mm | Dịch 0,68 s sau tiếp xúc, không ghi chốt mới khi đang chạy |
| Laser | M15, M19, M25, M29, M32, M36, M39, M43 | Đếm trên mặt trên, rời bệ để ngắt. Không dùng làm bệ nhận trợ lực |
| Trợ lực | Lực bật M04 hoặc M20. Khiên M02 và nạp lại M26. Cờ M34. Ad Lab đặt bình khí tại M01, bản thường đặt trên cung đầu. | Tăng trần bật đến 150%, khiên thường tối đa 3 lượt. Cờ tách riêng khỏi chốt lưu |
| Ba sao | M10, M22, M42 | Ghi trong vé chơi, tính thưởng lúc thắng |

Bể từ x = 2863 đến 6868 mm. Sau M05, mực nước từ 478 lên 687 mm trong 14 s. Dòng ngược khi rời M09 đạt 2.18 m/s². Túi khí tại M05, M08, M11, M14. Vùng cá trước M07, M12.

**[Các cực](../../../../../Studies/PetLife/Assets/MagneticField.cs).** Một hàng ứng với một vùng tác động, chỉ bật khi đang nhắm đến chốt đó. Cực hút (+) hay đẩy (−) tính theo khoảng cách của hạt tới tâm, không phải vật cản cứng. Khi neo đứng yên, lực này không kéo bật thân. Cực tắt khi xác nhận đích. Đường ngắm và bộ giải dùng chung hàm lực, không đọc đường giải mẫu. Đổi màn chỉ đổi dữ liệu.

| Đích | Tâm cực (mm) | Bán kính (mm) | Gia tốc đỉnh (m/s²) |
|---|---|---:|---:|
| M03 | 2152, 1125 | 282 | -3.15 |
| M06 | 3178, 319 | 225 | -3.4 |
| M09 | 4195, 404 | 232 | +3.6 |
| M11 | 4853, 187 | 225 | -3.4 |
| M14 | 5870, 444 | 232 | +3.6 |
| M16 | 6557, 822 | 292 | +4.5 |
| M19 | 7612, 1042 | 282 | -3.15 |
| M21 | 8330, 975 | 288 | -4.65 |
| M24 | 9076, 1907 | 292 | +4.5 |
| M26 | 8411, 2289 | 274 | -3.45 |
| M26 | 8345, 1999 | 262 | +3.55 |
| M29 | 7174, 1598 | 275 | +3.85 |
| M32 | 6015, 2188 | 279 | +4.1 |
| M32 | 6077, 1890 | 268 | -3.45 |
| M34 | 5292, 1992 | 292 | +4.5 |
| M36 | 4580, 1900 | 282 | -3.15 |
| M38 | 3857, 1960 | 288 | -4.65 |
| M40 | 3155, 2344 | 274 | -3.45 |
| M40 | 3089, 2054 | 262 | +3.55 |
| M42 | 2259, 2157 | 292 | +4.5 |
| M44 | 1172, 2165 | 288 | -4.65 |

## 6. Hình ảnh, animation và phản hồi

Giữ kính phòng lab, mạch mảnh, bệ sáng vừa và thân mềm nổi rõ. [Vòng cực](../../../../../Studies/PetLife/Assets/World/MagnetArt.cs) xanh có mũi tên hướng vào, đỏ cam hướng ra. Giảm chuyển động vẫn phải đọc được hướng. Chấm ngắm phản hồi khi kéo, âm chạm và mạch đổi ở lần đáp thật. Kiểm tra vòng không phủ mắt, nút và laser. Sau thắng hiển thị sao, XP, Drops và lựa chọn tiếp tục. Ảnh máy thật chờ [nhật ký](../../../../Verification/PetMagnet/README.md).

## 7. Độ khó và ngân sách runtime

| Hạng mục | Dự kiến | Thực đo |
|---|---|---|
| Chuỗi | 45 chốt, 1 lần đổi hướng, 18 chặng có cực, 3 chặng có cặp | Chưa đo người chơi |
| Thời điểm | 8 bệ laser. Theo dõi số lần hụt, thời gian qua phòng và chạm nhầm ở M43–M45 | Chưa đo người chơi |
| Vật lý | 2 bệ động. Kiểm tra lực cực trên mỗi hạt, preview và va chạm khi chuyển bệ | Chưa đo máy |
| Hình ảnh | Nước, cá, lực cản và cực tại vùng lặn. Đo CPU/GPU, cấp phát, GC và bộ nhớ, không giảm chất lượng vật lý | Chưa đo máy |

## 8. Chơi thử và hồi quy

| Ca | Điều phải kiểm | Bằng chứng |
|---|---|---|
| Đường chính và khác | Kéo thật, đủ chốt, ba sao, không dịch chuyển hộ | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Người mới và chơi lại | Đọc được hướng cực, ghi số lượt thử, so XP | Chưa kiểm chứng người chơi |
| Phục hồi | Thả chậm sau M09 khi nước đã đầy. So sánh hai lượt có và không có bình khí khi qua cá, không đổi lực cơ bản. Thử pause, retry, tải và hủy khi đang kéo | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Toàn thân | Không để sót hạt ở cửa. Không có tách hay transfer | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Chạm và camera | Bật từ hai mép, tránh che đích và HUD, thử nút gọi về | Chưa kiểm chứng thiết bị |
| Hồi quy | Phòng cũ C01–30 không có cực, thử chốt lưu và trợ lực | [Nhật ký](../../../../Verification/PetMagnet/README.md) |

Biến kiểm thử dự kiến `PET_ROOM=37`, `PET_QA=…/C37-bare-slow-controls-slime` và `…/C37-wander-slime`. Ghi lệnh đã chạy và kết quả riêng tại nhật ký. Sơ đồ không chứng minh đã qua phòng.

## 9. Bằng chứng hiệu năng trên thiết bị

[Lượt đo iPhone 13 Pro Max](../../../../Verification/PetMagnet/iPhone/review.html) · iOS 18.3.2, build 2026122216, Metal 60 Hz mục tiêu. C37 đạt 60,0 FPS trong 47,253 giây, P99 16,67 ms, dài nhất 16,69 ms. Còn cần thử Android, tách thời gian CPU và GPU, đo lặp lúc gọi về và chơi tay ở các đường khó.

## 10. Tích hợp, tương thích và nghiệm thu

[PetArchive](../../../../../Studies/PetLife/Assets/Model/PetArchive.cs) giữ ID cũ và dùng v19 khi cần lưu trạng thái mở rộng. Kiểm tra save trước C31, tải hai lần, tắt khi vừa qua cửa, chơi lại và so thưởng. Mở đường tới [C38](../C38/README.md). Khi cần quay lại bản cũ, dùng bản sao save tương thích trước nâng cấp, không hạ trực tiếp v19. Bản PM1 thêm cực và bố trí 45 chốt. Chưa nghiệm thu phần chưa có bằng chứng.
