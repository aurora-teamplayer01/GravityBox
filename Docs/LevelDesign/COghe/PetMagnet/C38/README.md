# C38 · Hot Circuit

[Magnet Lab](../README.md) · [Quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Luật hiện hành](../../../../../README.md) · [Kiến trúc](../../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../../COGHE_MOBILE_PERFORMANCE.md)

## 1. Định danh, phạm vi và trạng thái

Pet Life · Campaign 38/40 · ID lưu 38 · `COgheSlimeS138.unity` và `Room38.asset` do [LifeBuild](../../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) tạo. [MagnetLayout](../../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs) cung cấp hình học cho [TankLayout](../../../../../Studies/PetLife/Assets/Editor/TankLayout.cs). Codex · 22/12/2026 · `PM1-3d1a3ec589`. Phạm vi được giao gồm C31–40, giữ kéo thả, vật lý và trợ lực đã có. Đây là phương án mới trong phạm vi đó.

| Mốc | Điều kiện | Bằng chứng |
|---|---|---|
| Thiết kế | Mục tiêu, đường đi, kích thước | [Sơ đồ](route.svg) và các bảng dưới |
| Prototype | Thắng bằng thao tác thật, thử hụt | [Nhật ký kiểm chứng](../../../../Verification/PetMagnet/README.md) |
| Hoàn thiện | Đọc rõ góc máy, lực và chạm | Chưa kiểm chứng trên điện thoại |
| Nghiệm thu | Hồi quy, lưu và thiết bị | Đối chiếu nhật ký. Mục thiếu số liệu vẫn chưa kiểm chứng |

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Kết hợp · Lấy đà từ hơi nóng giữa các cực.** Quan sát quạt M06 đẩy ngang, còn luồng M10 chỉ nâng khi đang bay lên. Cực từ tiếp tục tác động trong lúc luồng tắt.

Sau C37, yêu cầu level ≥ 3, E6 trở lên, tổng tập ≥ 390, đã xong hướng dẫn, đang thức, không kiệt sức, no ≥ 25 và năng lượng ≥ 6. Đây là điều kiện tiến trình Pet Life. Thiết kế cho lực cơ bản sau khi mở, không đòi mua, buff, trợ lực hay xem video. Chỉ giải thích lực của chốt đang sáng. Giữ nguyên thao tác kéo rồi thả. Mở đường tới [C39](../C39/README.md). Lần đầu +3906 XP, chơi lại +1302 XP. Thành tích sao chỉ tăng, đủ ba sao thêm 3 Drops trong lượt hợp lệ.

## 3. Phác thảo, hình học, camera và thao tác

![C38 · Các lần đáp, cực từ, cơ quan, trợ lực và lỗ thoát](route.svg)

Mặt đứng **5364 × 4800 mm**, gốc dưới trái. Bệ 00 tại (4285, 145), tâm thân cao hơn 47 mm. Lỗ ở tường phải (5364, 4358). Đảo chiều tại M11, M23, M35. Nhãn trên sơ đồ phóng to để đọc. Bề rộng trong bảng là mặt đỡ thực. Δx lấy trị tuyệt đối, Δy có dấu, tính từ vị trí sau khi bệ trước dừng.

| Chốt cuối | Tâm mặt bệ (mm) | Rộng (mm) | Δx (mm) | Δy (mm) |
|---|---|---:|---:|---:|
| M43 | 3341, 4230 | 190 | 546 | 90 |
| M44 | 3907, 4110 | 190 | 566 | -120 |
| M45 | 4493, 4180 | 190 | 586 | 70 |
| M46 | 5099, 4290 | 190 | 606 | 110 |

Cố định hướng hộp, camera chính diện theo thân từ bệ 00. [Chạm và kéo](../../../../../Studies/PetLife/Assets/LifeTrain.cs) trong vùng chơi để ngắm, thả để bật. Kéo ngắn hơn ngưỡng phóng để bỏ lượt ngắm. Chạm nút gọi về thuộc HUD, không phát cú bật. Không chọn mảnh, không cần xoay, không điều khiển trong ống. Trên bệ cố định chỉ mặt trên bám, cạnh và đáy trơn. Kiểm tra riêng mặt đỡ của bệ động. Kiểm tra khoảng trống cho cả thân tại mỗi chỗ đổi hướng, vùng an toàn màn hình dọc, nút phải và viền cửa trên 430×932, 375×667 và 768×1024.

## 4. Lời giải, kết thúc và phục hồi

| Bước | Thao tác | Thay đổi | Dấu hiệu | Khi làm sai |
|---|---|---|---|---|
| 1 | Từ 00 đáp M01, M02 rồi M03 | 0 → 3 chốt | Chốt kế sáng | Bật lại về đúng chốt |
| 2 | Tận dụng bệ mát M08 và M13. Mang nêm từ M16 qua chổi M18 tới M20, đợi thang M22 lên hết. | Tiến theo thứ tự số | Mạch sáng theo tiếp xúc | Hạ lại trên bệ chưa ghi |
| 3 | Qua quạt M26 tới bệ lạnh M29. Chọn nhịp bật ở M34, làm mát M37 rồi ghép chìa M39 với M41. | Đủ 46 chốt, bệ dừng | Cửa hết chắn | Tìm chốt còn thiếu |
| 4 | Bật cả thân qua lỗ ở tường phải | Trong phòng → thoát | Bảng thắng, sao và XP | Trượt mép thì bật lại |

- **Đường khác.** Không có ngã rẽ. Thử cung cao và cung thấp đến cùng bệ. Không được bỏ chốt.
- **Thử sai.** Ở trong luồng nóng đến khi quá nhiệt, kiểm tra điểm đón lại và khả năng đi tiếp khi quạt đổi pha.
- **Rơi hụt.** Ưu tiên bật lại. Nếu neo dưới đích quá 480 mm đủ 1,2 s, kiểm tra cơ chế đón lại ở bệ đã đi qua. Khi rơi dưới cờ đã kích hoạt, giữ nút phải 2 s để trở về M36. Nhả sớm phải hủy thao tác.
- **Thất bại.** Laser sau 3 s khi hết khiên. Chờ phản hồi rồi chọn Retry. Không cộng lần thắng. Pause phải dừng đồng hồ, retry hủy lệnh và đặt lại cơ quan. Mở lại từ điểm lưu hợp lệ cần khôi phục vị trí xe và dấu in, không trả thưởng hai lần.
- Chỉ có một cơ thể, không dao, máy Q, chuyển khoang hoặc tách tụ. Chỉ mở cửa cuối khi [GlassCircuit](../../../../../Studies/PetLife/Assets/GlassCircuit.cs) ghi đủ tiếp xúc và bệ dừng. Phải đưa toàn thân qua cửa sau khi mở.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| Cơ quan | Vị trí và thông số | Phụ thuộc và cách đặt lại |
|---|---|---|
| Mạch | 00 → M01 → M46 → cửa | Đáp đúng mặt bằng ít nhất hai tiếp xúc. Retry về đầu |
| Chốt lưu | M08, M12, M15, M23, M29, M35, M38, M42 | Lưu khi đáp đúng. Không kích hoạt lại phần thưởng khi tải |
| Cơ quan | M03 bật mạch · M06 quạt ngang · M08 bệ làm mát · M10 luồng hơi · M13 bệ làm mát · M16 in nêm · M18 chổi quét · M20 rãnh nêm · M26 quạt ngang · M29 bệ làm mát · M32 bám có hạn · M34 luồng hơi · M37 bệ làm mát · M39 in chìa · M41 ổ khóa | Dấu in phải khớp ổ. Hết vạch bám sẽ bật khỏi bệ |
| Bệ động | M10 luồng hơi (+0, +130) · M22 thang nâng (+0, +113) · M34 luồng hơi (+0, +130) mm | Dịch 0,68 s sau tiếp xúc, không ghi chốt mới khi đang chạy |
| Laser | M05, M11, M14, M17, M24, M30, M33, M40, M44 | Đếm trên mặt trên, rời bệ để ngắt. Không dùng làm bệ nhận trợ lực |
| Trợ lực | Lực bật M04 hoặc M21. Khiên M02 và nạp lại M28. Cờ M36. | Tăng trần bật đến 150%, khiên thường tối đa 3 lượt. Cờ tách riêng khỏi chốt lưu |
| Ba sao | M09, M19, M43 | Ghi trong vé chơi, tính thưởng lúc thắng |

Không có bể. Kiểm tra mặt kính và vạch bám có hạn.

**[Các cực](../../../../../Studies/PetLife/Assets/MagneticField.cs).** Một hàng ứng với một vùng tác động, chỉ bật khi đang nhắm đến chốt đó. Cực hút (+) hay đẩy (−) tính theo khoảng cách của hạt tới tâm, không phải vật cản cứng. Khi neo đứng yên, lực này không kéo bật thân. Cực tắt khi xác nhận đích. Đường ngắm và bộ giải dùng chung hàm lực, không đọc đường giải mẫu. Đổi màn chỉ đổi dữ liệu.

| Đích | Tâm cực (mm) | Bán kính (mm) | Gia tốc đỉnh (m/s²) |
|---|---|---:|---:|
| M03 | 3375, 654 | 292 | +4.5 |
| M05 | 2651, 820 | 282 | -3.15 |
| M08 | 1567, 610 | 288 | -4.65 |
| M11 | 457, 1250 | 288 | -4.65 |
| M13 | 801, 1935 | 282 | -3.15 |
| M15 | 1504, 2049 | 274 | -3.45 |
| M15 | 1570, 1759 | 262 | +3.55 |
| M17 | 2294, 1677 | 292 | +4.5 |
| M20 | 3394, 1967 | 292 | +4.5 |
| M22 | 4102, 2080 | 288 | -4.65 |
| M25 | 4028, 3018 | 279 | +4.1 |
| M25 | 4090, 2720 | 268 | -3.45 |
| M28 | 2981, 3050 | 282 | -3.15 |
| M30 | 2225, 2762 | 292 | +4.5 |
| M32 | 1512, 2773 | 275 | +3.85 |
| M35 | 425, 3490 | 288 | -4.65 |
| M37 | 752, 3880 | 288 | -4.65 |
| M39 | 1561, 4333 | 279 | +4.1 |
| M39 | 1499, 4035 | 268 | -3.45 |
| M41 | 2222, 3928 | 275 | +3.85 |
| M43 | 3090, 4487 | 292 | +4.5 |
| M45 | 4185, 4185 | 288 | -4.65 |

## 6. Hình ảnh, animation và phản hồi

Giữ kính phòng lab, mạch mảnh, bệ sáng vừa và thân mềm nổi rõ. [Vòng cực](../../../../../Studies/PetLife/Assets/World/MagnetArt.cs) xanh có mũi tên hướng vào, đỏ cam hướng ra. Giảm chuyển động vẫn phải đọc được hướng. Chấm ngắm phản hồi khi kéo, âm chạm và mạch đổi ở lần đáp thật. Kiểm tra vòng không phủ mắt, nút và laser. Sau thắng hiển thị sao, XP, Drops và lựa chọn tiếp tục. Ảnh máy thật chờ [nhật ký](../../../../Verification/PetMagnet/README.md).

## 7. Độ khó và ngân sách runtime

| Hạng mục | Dự kiến | Thực đo |
|---|---|---|
| Chuỗi | 46 chốt, 3 lần đổi hướng, 19 chặng có cực, 3 chặng có cặp | Chưa đo người chơi |
| Thời điểm | 9 bệ laser. Theo dõi số lần hụt, thời gian qua phòng và chạm nhầm ở M44–M46 | Chưa đo người chơi |
| Vật lý | 3 bệ động. Kiểm tra lực cực trên mỗi hạt, preview và va chạm khi chuyển bệ | Chưa đo máy |
| Hình ảnh | Hai cực chồng vùng, kính và vệt bật. Đo CPU/GPU, cấp phát, GC và bộ nhớ, không giảm chất lượng vật lý | Chưa đo máy |

## 8. Chơi thử và hồi quy

| Ca | Điều phải kiểm | Bằng chứng |
|---|---|---|
| Đường chính và khác | Kéo thật, đủ chốt, ba sao, không dịch chuyển hộ | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Người mới và chơi lại | Đọc được hướng cực, ghi số lượt thử, so XP | Chưa kiểm chứng người chơi |
| Phục hồi | Ở trong luồng nóng đến khi quá nhiệt, kiểm tra điểm đón lại và khả năng đi tiếp khi quạt đổi pha. Thử pause, retry, tải và hủy khi đang kéo | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Toàn thân | Không để sót hạt ở cửa. Không có tách hay transfer | [Nhật ký](../../../../Verification/PetMagnet/README.md) |
| Chạm và camera | Bật từ hai mép, tránh che đích và HUD, thử nút gọi về | Chưa kiểm chứng thiết bị |
| Hồi quy | Phòng cũ C01–30 không có cực, thử chốt lưu và trợ lực | [Nhật ký](../../../../Verification/PetMagnet/README.md) |

Biến kiểm thử dự kiến `PET_ROOM=38`, `PET_QA=…/C38-bare-slow-controls-slime` và `…/C38-wander-slime`. Ghi lệnh đã chạy và kết quả riêng tại nhật ký. Sơ đồ không chứng minh đã qua phòng.

## 9. Bằng chứng hiệu năng trên thiết bị

[Lượt đo iPhone 13 Pro Max](../../../../Verification/PetMagnet/iPhone/review.html) · iOS 18.3.2, build 2026122216, Metal 60 Hz mục tiêu. C38 đạt 60,0 FPS trong 52,203 giây, P99 16,67 ms, dài nhất 16,8 ms. Còn cần thử Android, tách thời gian CPU và GPU, đo lặp lúc gọi về và chơi tay ở các đường khó.

## 10. Tích hợp, tương thích và nghiệm thu

[PetArchive](../../../../../Studies/PetLife/Assets/Model/PetArchive.cs) giữ ID cũ và dùng v19 khi cần lưu trạng thái mở rộng. Kiểm tra save trước C31, tải hai lần, tắt khi vừa qua cửa, chơi lại và so thưởng. Mở đường tới [C39](../C39/README.md). Khi cần quay lại bản cũ, dùng bản sao save tương thích trước nâng cấp, không hạ trực tiếp v19. Bản PM1 thêm cực và bố trí 46 chốt. Chưa nghiệm thu phần chưa có bằng chứng.
