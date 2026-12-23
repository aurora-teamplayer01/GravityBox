# C39 · Twin Cores

[Magnet Lab](../README.md) · [Quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Luật hiện hành](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

## 1. Định danh, phạm vi và trạng thái

Pet Life · Campaign 39/40 · ID lưu 39 · `COgheSlimeS139.unity` và `Room39.asset` do [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo. [MagnetLayout](../../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs) cung cấp hình học cho [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Codex · 22/12/2026 · `PM1-be71d3e3c8`. Phạm vi được giao gồm C31–40, giữ kéo thả, vật lý và trợ lực đã có. Đây là phương án mới trong phạm vi đó.

| Mốc | Điều kiện | Bằng chứng |
|---|---|---|
| Thiết kế | Mục tiêu, đường đi, kích thước | [Sơ đồ](route.svg) và các bảng dưới |
| Prototype | Thắng bằng thao tác thật, thử hụt | [Nhật ký kiểm chứng](../../../../Verification/PetMagnet/README.md) |
| Hoàn thiện | Đọc rõ góc máy, lực và chạm | Chưa kiểm chứng trên điện thoại |
| Nghiệm thu | Hồi quy, lưu và thiết bị | Đối chiếu nhật ký. Mục thiếu số liệu vẫn chưa kiểm chứng |

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Kết hợp · Quyết định sau khi ra khỏi bể.** Rời dòng ngược qua M11, băng qua M14. Ở M21, hai dải cùng cho qua nhưng đòi hỏi dấu khớp với ổ cuối nhánh.

Sau C38, yêu cầu level ≥ 3, E6 trở lên, tổng tập ≥ 390, đã xong hướng dẫn, đang thức, không kiệt sức, no ≥ 25 và năng lượng ≥ 6. Đây là điều kiện tiến trình Pet Life. Thiết kế cho lực cơ bản sau khi mở, không đòi mua, buff, trợ lực hay xem video. Chỉ giải thích lực của chốt đang sáng. Giữ nguyên thao tác kéo rồi thả. Mở đường tới [C40](../C40/README.md). Lần đầu +4494 XP, chơi lại +1498 XP. Thành tích sao chỉ tăng, đủ ba sao thêm 3 Drops trong lượt hợp lệ.

## 3. Phác thảo, hình học, camera và thao tác

![C39 · Các lần đáp, cực từ, cơ quan, trợ lực và lỗ thoát](route.svg)

Mặt đứng **6906 × 3820 mm**, gốc dưới trái. Bệ 00 tại (540, 650), tâm thân cao hơn 47 mm. Lỗ ở trần (6677, 3820). Đảo chiều tại M17, M33. Nhãn trên sơ đồ phóng to để đọc. Bề rộng trong bảng là mặt đỡ thực. Δx lấy trị tuyệt đối, Δy có dấu, tính từ vị trí sau khi bệ trước dừng.

| Chốt cuối | Tâm mặt bệ (mm) | Rộng (mm) | Δx (mm) | Δy (mm) |
|---|---|---:|---:|---:|
| M44 | 4655, 3130 | 190 | 550 | -70 |
| M45 | 5225, 3270 | 190 | 570 | 140 |
| M46 | 5815, 3380 | 190 | 590 | 110 |
| M47 | 6425, 3470 | 190 | 610 | 90 |

Cố định hướng hộp, camera chính diện theo thân từ bệ 00. [Chạm và kéo](../../../../../Studies/PetLife/Assets/LifeTrain.cs) trong vùng chơi để ngắm, thả để bật. Kéo ngắn hơn ngưỡng phóng để bỏ lượt ngắm. Chạm nút gọi về thuộc HUD, không phát cú bật. Không chọn mảnh, không cần xoay, không điều khiển trong ống. Trên bệ cố định chỉ mặt trên bám, cạnh và đáy trơn. Kiểm tra riêng mặt đỡ của bệ động. Kiểm tra khoảng trống cho cả thân tại mỗi chỗ đổi hướng, vùng an toàn màn hình dọc, nút phải và viền cửa trên 430×932, 375×667 và 768×1024.

## 4. Lời giải, kết thúc và phục hồi

| Bước | Thao tác | Thay đổi | Dấu hiệu | Khi làm sai |
|---|---|---|---|---|
| 1 | Từ 00 đáp M01, M02 rồi M03 | 0 → 3 chốt | Chốt kế sáng | Bật lại về đúng chốt |
| 2 | Nạp hơi M05, M08, M11, M13. Chọn nhánh chìa tại M21, qua hai chốt giữa rồi đặt vào M24. | Tiến theo thứ tự số | Mạch sáng theo tiếp xúc | Hạ lại trên bệ chưa ghi |
| 3 | Đi xe M28 và thang M32. Mang đĩa M35 qua chổi M37 để vào M39. Qua bệ bám M41 rồi giữ nhịp qua quãng cuối. | Đủ 47 chốt, bệ dừng | Cửa hết chắn | Tìm chốt còn thiếu |
| 4 | Bật cả thân qua lỗ ở trần | Trong phòng → thoát | Bảng thắng, sao và XP | Trượt mép thì bật lại |

- **Đường khác.** Chọn đường phụ từ M21b đến M24b. In nêm → Công tắc → Công tắc → Rãnh nêm. Trở lại M20 để đổi nhánh trước khi nhập lại tại M25.
- **Thử sai.** Đi nhánh nêm rồi tải lại sau khi đã nhập đường chính. Kiểm tra không còn dấu nêm ở khuôn đĩa M35.
- **Rơi hụt.** Ưu tiên bật lại. Nếu neo dưới đích quá 480 mm đủ 1,2 s, kiểm tra cơ chế đón lại ở bệ đã đi qua. Khi rơi dưới cờ đã kích hoạt, giữ nút phải 2 s để trở về M34. Nhả sớm phải hủy thao tác.
- **Thất bại.** Laser sau 3 s khi hết khiên, cạn khí hoặc bị cá bắt. Chờ phản hồi rồi chọn Retry. Không cộng lần thắng. Pause phải dừng đồng hồ, retry hủy lệnh và đặt lại cơ quan. Mở lại từ điểm lưu hợp lệ cần khôi phục vị trí xe và dấu in, không trả thưởng hai lần.
- Chỉ có một cơ thể, không dao, máy Q, chuyển khoang hoặc tách tụ. Chỉ mở cửa cuối khi [GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) ghi đủ tiếp xúc và bệ dừng. Phải đưa toàn thân qua cửa sau khi mở.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| Cơ quan | Vị trí và thông số | Phụ thuộc và cách đặt lại |
|---|---|---|
| Mạch | 00 → M01 → M47 → cửa | Đáp đúng mặt bằng ít nhất hai tiếp xúc. Retry về đầu |
| Chốt lưu | M05, M08, M11, M13, M15, M19, M26, M31, M36, M42 | Lưu khi đáp đúng. Không kích hoạt lại phần thưởng khi tải |
| Cơ quan | M03 bật mạch · M14 phao nổi · M16 bám có hạn · M21 in chìa · M22 công tắc · M23 công tắc · M24 ổ khóa · M35 in đĩa · M37 chổi quét · M39 ổ đĩa · M41 bám có hạn | Dấu in phải khớp ổ. Hết vạch bám sẽ bật khỏi bệ |
| Bệ động | M14 phao nổi (+0, +110) · M28 xe trượt (-115, +0) · M32 thang nâng (+0, +130) mm | Dịch 0,68 s sau tiếp xúc, không ghi chốt mới khi đang chạy |
| Laser | M12, M17, M18, M29, M33, M38, M40, M43, M46 | Đếm trên mặt trên, rời bệ để ngắt. Không dùng làm bệ nhận trợ lực |
| Trợ lực | Lực bật M04 hoặc M20. Khiên M02 và nạp lại M27. Cờ M34. Ad Lab đặt bình khí tại M01, bản thường đặt trên cung đầu. | Tăng trần bật đến 150%, khiên thường tối đa 3 lượt. Cờ tách riêng khỏi chốt lưu |
| Ba sao | M09, M25, M44 | Ghi trong vé chơi, tính thưởng lúc thắng |

Bể từ x = 2165 đến 5510 mm. Sau M05, mực nước từ 512 lên 725 mm trong 13 s. Dòng ngược khi rời M10 đạt 2.24 m/s². Túi khí tại M05, M08, M11, M13. Vùng cá trước M06, M10.

**[Các cực](../../../../../Studies/PetLife/Assets/MagneticField.cs).** Một hàng ứng với một vùng tác động, chỉ bật khi đang nhắm đến chốt đó. Cực hút (+) hay đẩy (−) tính theo khoảng cách của hạt tới tâm, không phải vật cản cứng. Khi neo đứng yên, lực này không kéo bật thân. Cực tắt khi xác nhận đích. Đường ngắm và bộ giải dùng chung hàm lực, không đọc đường giải mẫu. Đổi màn chỉ đổi dữ liệu.

| Đích | Tâm cực (mm) | Bán kính (mm) | Gia tốc đỉnh (m/s²) |
|---|---|---:|---:|
| M03 | 1456, 1182 | 282 | -3.15 |
| M05 | 2142, 567 | 288 | -4.65 |
| M07 | 2810, 187 | 225 | -3.4 |
| M09 | 3497, 409 | 232 | +3.6 |
| M12 | 4502, 422 | 232 | +3.6 |
| M14 | 5194, 827 | 292 | +4.5 |
| M16 | 5875, 970 | 288 | -4.65 |
| M19 | 5868, 1923 | 279 | +4.1 |
| M19 | 5930, 1625 | 268 | -3.45 |
| M26 | 3375, 2144 | 274 | -3.45 |
| M26 | 3309, 1854 | 262 | +3.55 |
| M28 | 2610, 1645 | 288 | -4.65 |
| M30 | 1751, 2300 | 282 | -3.15 |
| M32 | 973, 2623 | 279 | +4.1 |
| M32 | 1035, 2325 | 268 | -3.45 |
| M34 | 654, 3067 | 292 | +4.5 |
| M36 | 1356, 3510 | 282 | -3.15 |
| M39 | 2442, 2910 | 288 | -4.65 |
| M41 | 3251, 3353 | 279 | +4.1 |
| M41 | 3189, 3055 | 268 | -3.45 |
| M43 | 3949, 3532 | 292 | +4.5 |
| M45 | 4902, 3514 | 274 | -3.45 |
| M45 | 4968, 3224 | 262 | +3.55 |
| M47 | 6105, 3465 | 288 | -4.65 |

## 6. Hình ảnh, animation và phản hồi

Giữ kính phòng lab, mạch mảnh, bệ sáng vừa và thân mềm nổi rõ. [Vòng cực](../../../../../Studies/PetLife/Assets/World/MagnetArt.cs) xanh có mũi tên hướng vào, đỏ cam hướng ra. Giảm chuyển động vẫn phải đọc được hướng. Chấm ngắm phản hồi khi kéo, âm chạm và mạch đổi ở lần đáp thật. Kiểm tra vòng không phủ mắt, nút và laser. Sau thắng hiển thị sao, XP, Drops và lựa chọn tiếp tục. Ảnh máy thật chờ [nhật ký](../../../../Verification/PetMagnet/README.md).

## 7. Độ khó và ngân sách runtime

| Hạng mục | Dự kiến | Thực đo |
|---|---|---|
| Chuỗi | 47 chốt, 2 lần đổi hướng, 19 chặng có cực, 5 chặng có cặp | Chưa đo người chơi |
| Thời điểm | 9 bệ laser. Theo dõi số lần hụt, thời gian qua phòng và chạm nhầm ở M45–M47 | Chưa đo người chơi |
| Vật lý | 3 bệ động. Kiểm tra lực cực trên mỗi hạt, preview và va chạm khi chuyển bệ | Chưa đo máy |
| Hình ảnh | Nước, cá, lực cản và cực tại vùng lặn. Đo CPU/GPU, cấp phát, GC và bộ nhớ, không giảm chất lượng vật lý | Chưa đo máy |

## 8. Chơi thử và hồi quy

| Ca | Điều phải kiểm | Bằng chứng |
|---|---|---|
| Đường chính và khác | Kéo thật, đủ chốt, ba sao, không dịch chuyển hộ | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Người mới và chơi lại | Đọc được hướng cực, ghi số lượt thử, so XP | Chưa kiểm chứng người chơi |
| Phục hồi | Đi nhánh nêm rồi tải lại sau khi đã nhập đường chính. Kiểm tra không còn dấu nêm ở khuôn đĩa M35. Thử pause, retry, tải và hủy khi đang kéo | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Toàn thân | Không để sót hạt ở cửa. Không có tách hay transfer | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Chạm và camera | Bật từ hai mép, tránh che đích và HUD, thử nút gọi về | Chưa kiểm chứng thiết bị |
| Hồi quy | Phòng cũ C01–30 không có cực, thử chốt lưu và trợ lực | [Nhật ký](../../../../Verification/PetMagnet/README.md) |

Biến kiểm thử dự kiến `PET_ROOM=39`, `PET_QA=…/C39-bare-slow-controls-slime` và `…/C39-wander-slime`. Ghi lệnh đã chạy và kết quả riêng tại nhật ký. Sơ đồ không chứng minh đã qua phòng.

## 9. Bằng chứng hiệu năng trên thiết bị

[Lượt đo iPhone 13 Pro Max](../../../../Verification/PetMagnet/iPhone/review.html) · iOS 18.3.2, build 2026122216, Metal 60 Hz mục tiêu. C39 đạt 60,0 FPS trong 50,053 giây, P99 16,67 ms, dài nhất 16,69 ms. Còn cần thử Android, tách thời gian CPU và GPU, đo lặp lúc gọi về và chơi tay ở các đường khó.

## 10. Tích hợp, tương thích và nghiệm thu

[PetArchive](../../../../../Studies/PetLife/Assets/Model/PetArchive.cs) giữ ID cũ và dùng v19 khi cần lưu trạng thái mở rộng. Kiểm tra save trước C31, tải hai lần, tắt khi vừa qua cửa, chơi lại và so thưởng. Mở đường tới [C40](../C40/README.md). Khi cần quay lại bản cũ, dùng bản sao save tương thích trước nâng cấp, không hạ trực tiếp v19. Bản PM1 thêm cực và bố trí 47 chốt. Chưa nghiệm thu phần chưa có bằng chứng.
