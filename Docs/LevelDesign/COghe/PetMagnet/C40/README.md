# C40 · Magnetic Storm

[Magnet Lab](../README.md) · [Quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Luật hiện hành](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

## 1. Định danh, phạm vi và trạng thái

Pet Life · Campaign 40/40 · ID lưu 40 · `COgheSlimeS140.unity` và `Room40.asset` do [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo. [MagnetLayout](../../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs) cung cấp hình học cho [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Codex · 22/12/2026 · `PM1-1b04da10ec`. Phạm vi được giao gồm C31–40, giữ kéo thả, vật lý và trợ lực đã có. Đây là phương án mới trong phạm vi đó.

| Mốc | Điều kiện | Bằng chứng |
|---|---|---|
| Thiết kế | Mục tiêu, đường đi, kích thước | [Sơ đồ](route.svg) và các bảng dưới |
| Prototype | Thắng bằng thao tác thật, thử hụt | [Nhật ký kiểm chứng](../../../../Verification/PetMagnet/README.md) |
| Hoàn thiện | Đọc rõ góc máy, lực và chạm | Chưa kiểm chứng trên điện thoại |
| Nghiệm thu | Hồi quy, lưu và thiết bị | Đối chiếu nhật ký. Mục thiếu số liệu vẫn chưa kiểm chứng |

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Boss · Đọc đồng thời mặt nước, nhịp nhiệt và hai cực.** Các cực chỉ còn màu và hướng mũi tên. Người chơi đã biết đọc dòng ngược, bệ mát và dấu in từ chín phòng trước.

Sau C39, yêu cầu level ≥ 3, E6 trở lên, tổng tập ≥ 390, đã xong hướng dẫn, đang thức, không kiệt sức, no ≥ 25 và năng lượng ≥ 6. Đây là điều kiện tiến trình Pet Life. Thiết kế cho lực cơ bản sau khi mở, không đòi mua, buff, trợ lực hay xem video. Boss tự khám phá. Không hiển thị chuỗi thao tác hoặc lời giải. Duy trì cảnh báo nguy hiểm. Hoàn tất chương và trở lại các phòng đã mở. Lần đầu +5169 XP, chơi lại +1723 XP. Thành tích sao chỉ tăng, đủ ba sao thêm 3 Drops trong lượt hợp lệ.

## 3. Phác thảo, hình học, camera và thao tác

![C40 · Các lần đáp, cực từ, cơ quan, trợ lực và lỗ thoát](route.svg)

Mặt đứng **7150 × 3980 mm**, gốc dưới trái. Bệ 00 tại (820, 665), tâm thân cao hơn 47 mm. Lỗ ở trần (6733, 3980). Đảo chiều tại M17, M34. Nhãn trên sơ đồ phóng to để đọc. Bề rộng trong bảng là mặt đỡ thực. Δx lấy trị tuyệt đối, Δy có dấu, tính từ vị trí sau khi bệ trước dừng.

| Chốt cuối | Tâm mặt bệ (mm) | Rộng (mm) | Δx (mm) | Δy (mm) |
|---|---|---:|---:|---:|
| M45 | 4699, 3300 | 184 | 554 | 60 |
| M46 | 5273, 3470 | 184 | 574 | 170 |
| M47 | 5867, 3540 | 184 | 594 | 70 |
| M48 | 6481, 3630 | 184 | 614 | 90 |

Cố định hướng hộp, camera chính diện theo thân từ bệ 00. [Chạm và kéo](../../../../../Studies/PetLife/Assets/LifeTrain.cs) trong vùng chơi để ngắm, thả để bật. Kéo ngắn hơn ngưỡng phóng để bỏ lượt ngắm. Chạm nút gọi về thuộc HUD, không phát cú bật. Không chọn mảnh, không cần xoay, không điều khiển trong ống. Trên bệ cố định chỉ mặt trên bám, cạnh và đáy trơn. Kiểm tra riêng mặt đỡ của bệ động. Kiểm tra khoảng trống cho cả thân tại mỗi chỗ đổi hướng, vùng an toàn màn hình dọc, nút phải và viền cửa trên 430×932, 375×667 và 768×1024.

## 4. Lời giải, kết thúc và phục hồi

| Bước | Thao tác | Thay đổi | Dấu hiệu | Khi làm sai |
|---|---|---|---|---|
| 1 | Từ 00 đáp M01, M02 rồi M03 | 0 → 3 chốt | Chốt kế sáng | Bật lại về đúng chốt |
| 2 | Hồ sơ kiểm thử nội bộ. Lấy hơi M08 rồi qua dòng, tránh cá trước khi lên phao M14. Qua quạt M19, hạ nhiệt M21. Chọn nhánh đĩa M25 đến M28. | Tiến theo thứ tự số | Mạch sáng theo tiếp xúc | Hạ lại trên bệ chưa ghi |
| 3 | Dùng nhịp hơi M33, làm mát M35 rồi lấy chìa M38. Qua chổi M40 và ổ M42. Đáp liên tiếp trên M46 và M47 mà không chờ cháy, mở M48 rồi tìm lỗ trần. | Đủ 48 chốt, bệ dừng | Cửa hết chắn | Tìm chốt còn thiếu |
| 4 | Bật cả thân qua lỗ ở trần | Trong phòng → thoát | Bảng thắng, sao và XP | Trượt mép thì bật lại |

- **Đường khác.** Chọn đường phụ từ M25b đến M28b. In chìa → Bệ thường → Bệ thường → Ổ khóa. Trở lại M24 để đổi nhánh trước khi nhập lại tại M29.
- **Thử sai.** Thử nhánh chìa, rơi sau M46, giữ gọi về rồi nhả sớm. Thử lại đủ hai giây và kiểm tra không cộng lại sao hay thưởng.
- **Rơi hụt.** Ưu tiên bật lại. Nếu neo dưới đích quá 480 mm đủ 1,2 s, kiểm tra cơ chế đón lại ở bệ đã đi qua. Khi rơi dưới cờ đã kích hoạt, giữ nút phải 2 s để trở về M36. Nhả sớm phải hủy thao tác.
- **Thất bại.** Laser sau 3 s khi hết khiên, cạn khí hoặc bị cá bắt. Chờ phản hồi rồi chọn Retry. Không cộng lần thắng. Pause phải dừng đồng hồ, retry hủy lệnh và đặt lại cơ quan. Mở lại từ điểm lưu hợp lệ cần khôi phục vị trí xe và dấu in, không trả thưởng hai lần.
- Chỉ có một cơ thể, không dao, máy Q, chuyển khoang hoặc tách tụ. Chỉ mở cửa cuối khi [GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) ghi đủ tiếp xúc và bệ dừng. Phải đưa toàn thân qua cửa sau khi mở.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| Cơ quan | Vị trí và thông số | Phụ thuộc và cách đặt lại |
|---|---|---|
| Mạch | 00 → M01 → M48 → cửa | Đáp đúng mặt bằng ít nhất hai tiếp xúc. Retry về đầu |
| Chốt lưu | M05, M08, M11, M13, M15, M18, M23, M29, M34, M39, M44 | Lưu khi đáp đúng. Không kích hoạt lại phần thưởng khi tải |
| Cơ quan | M03 bật mạch · M14 phao nổi · M16 bám có hạn · M19 quạt ngang · M21 bệ làm mát · M25 in đĩa · M26 công tắc · M27 công tắc · M28 ổ đĩa · M30 bám có hạn · M33 luồng hơi · M35 bệ làm mát · M38 in chìa · M40 chổi quét · M42 ổ khóa | Dấu in phải khớp ổ. Hết vạch bám sẽ bật khỏi bệ |
| Bệ động | M14 phao nổi (+0, +130) · M33 luồng hơi (+0, +112) mm | Dịch 0,68 s sau tiếp xúc, không ghi chốt mới khi đang chạy |
| Laser | M06, M10, M17, M20, M32, M37, M41, M43, M46, M47 | Đếm trên mặt trên, rời bệ để ngắt. Không dùng làm bệ nhận trợ lực |
| Trợ lực | Lực bật M04 hoặc M22. Khiên M02 và nạp lại M31. Cờ M36. Ad Lab đặt bình khí tại M01, bản thường đặt trên cung đầu. | Tăng trần bật đến 150%, khiên thường tối đa 3 lượt. Cờ tách riêng khỏi chốt lưu |
| Ba sao | M09, M24, M45 | Ghi trong vé chơi, tính thưởng lúc thắng |

Bể từ x = 2440 đến 5785 mm. Sau M05, mực nước từ 520 lên 765 mm trong 11 s. Dòng ngược khi rời M09 đạt 2.32 m/s². Túi khí tại M05, M08, M11, M13. Vùng cá trước M07, M12.

**[Các cực](../../../../../Studies/PetLife/Assets/MagneticField.cs).** Một hàng ứng với một vùng tác động, chỉ bật khi đang nhắm đến chốt đó. Cực hút (+) hay đẩy (−) tính theo khoảng cách của hạt tới tâm, không phải vật cản cứng. Khi neo đứng yên, lực này không kéo bật thân. Cực tắt khi xác nhận đích. Đường ngắm và bộ giải dùng chung hàm lực, không đọc đường giải mẫu. Đổi màn chỉ đổi dữ liệu.

| Đích | Tâm cực (mm) | Bán kính (mm) | Gia tốc đỉnh (m/s²) |
|---|---|---:|---:|
| M03 | 1724, 1149 | 292 | +4.5 |
| M05 | 2436, 875 | 282 | -3.15 |
| M07 | 3085, 194 | 225 | -3.4 |
| M09 | 3772, 402 | 232 | +3.6 |
| M11 | 4430, 164 | 225 | -3.4 |
| M13 | 5107, 499 | 232 | +3.6 |
| M15 | 5787, 745 | 288 | -4.65 |
| M17 | 6544, 1397 | 292 | +4.5 |
| M20 | 5768, 2055 | 282 | -3.15 |
| M22 | 4978, 1868 | 279 | +4.1 |
| M22 | 5040, 1570 | 268 | -3.45 |
| M24 | 4280, 2032 | 292 | +4.5 |
| M30 | 2123, 2264 | 274 | -3.45 |
| M30 | 2057, 1974 | 262 | +3.55 |
| M32 | 1375, 2045 | 288 | -4.65 |
| M34 | 600, 2793 | 292 | +4.5 |
| M36 | 1071, 3203 | 279 | +4.1 |
| M36 | 1009, 2905 | 268 | -3.45 |
| M38 | 1751, 3415 | 282 | -3.15 |
| M41 | 2874, 3307 | 292 | +4.5 |
| M43 | 3564, 3629 | 274 | -3.45 |
| M43 | 3630, 3339 | 262 | +3.55 |
| M45 | 4407, 3310 | 288 | -4.65 |
| M46 | 5008, 3687 | 292 | +4.5 |
| M47 | 5574, 3855 | 282 | -3.15 |
| M48 | 6218, 3898 | 279 | +4.1 |
| M48 | 6156, 3600 | 268 | -3.45 |

## 6. Hình ảnh, animation và phản hồi

Giữ kính phòng lab, mạch mảnh, bệ sáng vừa và thân mềm nổi rõ. [Vòng cực](../../../../../Studies/PetLife/Assets/World/MagnetArt.cs) xanh có mũi tên hướng vào, đỏ cam hướng ra. Giảm chuyển động vẫn phải đọc được hướng. Chấm ngắm phản hồi khi kéo, âm chạm và mạch đổi ở lần đáp thật. Kiểm tra vòng không phủ mắt, nút và laser. Sau thắng hiển thị sao, XP, Drops và lựa chọn tiếp tục. Ảnh máy thật chờ [nhật ký](../../../../Verification/PetMagnet/README.md).

## 7. Độ khó và ngân sách runtime

| Hạng mục | Dự kiến | Thực đo |
|---|---|---|
| Chuỗi | 48 chốt, 2 lần đổi hướng, 22 chặng có cực, 5 chặng có cặp | Chưa đo người chơi |
| Thời điểm | 10 bệ laser. Theo dõi số lần hụt, thời gian qua phòng và chạm nhầm ở M46–M48 | Chưa đo người chơi |
| Vật lý | 2 bệ động. Kiểm tra lực cực trên mỗi hạt, preview và va chạm khi chuyển bệ | Chưa đo máy |
| Hình ảnh | Nước, cá, lực cản và cực tại vùng lặn. Đo CPU/GPU, cấp phát, GC và bộ nhớ, không giảm chất lượng vật lý | Chưa đo máy |

## 8. Chơi thử và hồi quy

| Ca | Điều phải kiểm | Bằng chứng |
|---|---|---|
| Đường chính và khác | Kéo thật, đủ chốt, ba sao, không dịch chuyển hộ | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Người mới và chơi lại | Đọc được hướng cực, ghi số lượt thử, so XP | Chưa kiểm chứng người chơi |
| Phục hồi | Thử nhánh chìa, rơi sau M46, giữ gọi về rồi nhả sớm. Thử lại đủ hai giây và kiểm tra không cộng lại sao hay thưởng. Thử pause, retry, tải và hủy khi đang kéo | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Toàn thân | Không để sót hạt ở cửa. Không có tách hay transfer | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Chạm và camera | Bật từ hai mép, tránh che đích và HUD, thử nút gọi về | Chưa kiểm chứng thiết bị |
| Hồi quy | Phòng cũ C01–30 không có cực, thử chốt lưu và trợ lực | [Nhật ký](../../../../Verification/PetMagnet/README.md) |

Biến kiểm thử dự kiến `PET_ROOM=40`, `PET_QA=…/C40-bare-slow-controls-slime` và `…/C40-wander-slime`. Ghi lệnh đã chạy và kết quả riêng tại nhật ký. Sơ đồ không chứng minh đã qua phòng.

## 9. Bằng chứng hiệu năng trên thiết bị

[Lượt đo iPhone 13 Pro Max](../../../../Verification/PetMagnet/iPhone/review.html) · iOS 18.3.2, build 2026122216, Metal 60 Hz mục tiêu. C40 đạt 60,0 FPS trong 52,22 giây, P99 16,67 ms, dài nhất 16,67 ms. Còn cần thử Android, tách thời gian CPU và GPU, đo lặp lúc gọi về và chơi tay ở các đường khó.

## 10. Tích hợp, tương thích và nghiệm thu

[PetArchive](../../../../../Studies/PetLife/Assets/Model/PetArchive.cs) giữ ID cũ và dùng v19 khi cần lưu trạng thái mở rộng. Kiểm tra save trước C31, tải hai lần, tắt khi vừa qua cửa, chơi lại và so thưởng. Hoàn tất chương và trở lại các phòng đã mở. Khi cần quay lại bản cũ, dùng bản sao save tương thích trước nâng cấp, không hạ trực tiếp v19. Bản PM1 thêm cực và bố trí 48 chốt. Chưa nghiệm thu phần chưa có bằng chứng.
