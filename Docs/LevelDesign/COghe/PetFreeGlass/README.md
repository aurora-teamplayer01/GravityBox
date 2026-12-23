# COghe Pet Life · C11–C20 · Vượt hộp theo cách của mình

**Thiết kế thử ngày 23/12/2026.** Sau mười bài làm quen, người chơi hiểu cách kéo và thả. Từ C11, nhiệm vụ còn lại là tìm mặt cần bám và chọn cách dùng đà. Một cú bắn khéo có thể thay nhiều cú ngắn. Các con số, ký hiệu chốt và đường gợi ý dưới đây dành cho đội thiết kế.

| Phòng | Câu hỏi người chơi tự trả lời | Khoảnh khắc đáng nhớ |
| --- | --- | --- |
| [C11 · Low Road](C11/README.md) | Đi xuyên chân vách hay vượt qua đỉnh? | Lướt sát sàn qua khe, mở khóa rồi vòng ngược trên cao. |
| [C12 · Jet Stream](C12/README.md) | Rời cột gió ở đâu? | Đổi từ bay lên sang bay ngang ngay trên không. |
| [C13 · Underbelly](C13/README.md) | Có thể xuất phát từ đáy một bệ không? | Treo ngược, ngắm và bật khỏi bụng bệ. |
| [C14 · Bank Shot](C14/README.md) | Đập vào mặt nào để đổi hướng mà vẫn bay lên? | Liên tiếp đổi hướng trong khe gió. |
| [C15 · Thin Ice](C15/README.md) | Chọn đi vòng hay lấy đà phá vách? | Phá một lối mới bằng hai cú thường hoặc một cú có trợ lực. |
| [C16 · Dive Bell](C16/README.md) | Lặn từ phía nào sẽ được dòng đẩy? | Chui dưới nước rồi bật lên trong luồng gió. |
| [C17 · Cross Current](C17/README.md) | Khi nào nên ngoi lên để né dòng? | Buông khỏi mặt dưới, xuôi dòng tới khóa đáy. |
| [C18 · Pulse Gate](C18/README.md) | Hai cửa cùng mở trong bao lâu? | Một cú bắn qua cả hai cửa. |
| [C19 · Ricochet](C19/README.md) | Có thể lấy đà từ tấm nảy thứ ba ở đâu? | Đổi hướng trong hẻm nảy, đến chốt trên mặt ngược. |
| [C20 · Storm Drain](C20/README.md) | Đường quay về cao có dễ hơn bơi ngược ra không? | Va rồi bật về khóa đáy, phá vách và thoát nhờ gió trên cao. |

## Phạm vi thay thế

Đợt này chỉ đổi các phòng C11–C20 của **Pet Life** theo phản hồi thử 40 phòng. [Các hồ sơ PetFlood cũ](../PetFlood/) giữ nguyên để đối chiếu. C01–C10 giữ vai trò hướng dẫn. Chưa nhân rộng thiết kế thử sang C21–C40. Đây là catalog riêng của Pet Life, tách khỏi 65 màn Spatial của bản phát hành.

- [FreePlan](../../../../Studies/PetLife/Assets/Editor/FreePlan.cs) lưu hình học bằng mm, gốc ở góc trái dưới, chiều dương sang phải và lên trên. Sơ đồ trong từng hồ sơ dùng vị trí tương đối, phóng to khe để tiện đọc. Dùng tọa độ gốc khi đối chiếu collider và đồ họa.
- [LifeBuild](../../../../Studies/PetLife/Assets/Editor/LifeBuild.cs) dựng lại vỏ phòng từ bản sao S1. [TankLayout](../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) đặt lỗ, mặt và camera. Giữ cách kéo ngược và thả của Slime. Không xoay hộp, không chọn riêng hạt, không thêm nút đổi hướng giữa không trung.
- [GlassCircuit](../../../../Studies/PetLife/Assets/GlassCircuit.cs) kiểm tra mặt thực sự đỡ cơ thể. [FreeGlass](../../../../Studies/PetLife/Assets/FreeGlass.cs) ghi chốt độc lập. Từng chốt cần ít nhất hai tiếp xúc đỡ cùng hướng trên vùng đã đánh dấu. Chạm lại chốt đã nhận không tắt nó. Cửa cuối mở khi tất cả chốt sáng. Trợ lực, điểm hồi, sao và đường đi qua các bệ khác đều nằm ngoài điều kiện mở.
- [FreeGlassMotion](../../../../Studies/PetLife/Assets/FreeGlassMotion.cs) nhận vận tốc, điểm chạm, hình học và thời gian mô phỏng. Hướng phản xạ theo pháp tuyến mặt chạm. Cửa đang khép phải chờ hạt cuối qua. Không dùng tọa độ chốt để bẻ đường bóng. [TankChamber](../../../../Studies/PetLife/Assets/TankChamber.cs) cùng dùng lực môi trường cho đường ngắm và từng hạt đang bay.
- Hạt giữ nguyên khối lượng. Phải thử khả năng qua bằng chỉ số đủ mở phòng và bỏ qua trợ lực. Chi phí chăm sóc, quyền chơi và thưởng dùng kinh tế Pet Life hiện hành. Kiểm xem lần thắng mới và lần chơi lại được tính đúng một lần theo [mô hình](../../../../Studies/PetLife/Assets/Model/PetLifeModel.cs).
- Khi nạp lại, trường `AirStop` dùng bit 7 để phân biệt sơ đồ mới. Ba bit thấp lưu chốt, bit 3 ghi mốc hồi, bit 4 ghi vỡ, bit 5 ghi nứt. Mỗi bản vẽ hiện có tối đa một tấm giòn. Nếu tăng số tấm độc lập, cần mở rộng biểu diễn trước. Không diễn giải số bệ của bản cũ thành cờ chốt.

## Ma trận thử chung

| Ca | Cần quan sát |
| --- | --- |
| Lần đầu | Ghi điểm người mới dừng, chốt họ chọn trước, chạm nhầm, thời gian suy nghĩ, retry, hiểu tác dụng cơ quan bằng tín hiệu nào. |
| Có kinh nghiệm | Chơi tuyến gợi ý và tuyến thay thế qua thao tác thật. Đảo thứ tự khóa, chạm lặp, chạm trái mặt, đụng cửa sớm. Thử đủ ba sao riêng. |
| Lỗi và phục hồi | Cố tình rơi xuống đáy, kẹt góc, kéo ra ngoài vùng rồi thả, hủy bằng pause hoặc chuyển ứng dụng. Kiểm lúc tiếp tục không tự bắn và không đòi mở lại pause. |
| Thắng và lưu | Đủ cả 32 hạt qua lỗ cuối, một lần xác nhận thắng. Không có máy chia, dao hay cổng chuyển. Thử retry, mở lại khi còn lượt, tải bản lưu cũ, gián đoạn lúc cộng thưởng, đi sang màn tiếp. |
| Hình ảnh | Đối chiếu cửa và chốt từng mặt lúc chưa mở, đã mở và hồi lượt. Kiểm các góc kính, đầu mũi kéo, màn dọc 430 × 932 và máy tính bảng 768 × 1024. |
| Chi phí | So cùng máy và cùng bản thiết lập sau khi làm nóng. Ghi mẫu máy, OS, build, mã nguồn, SHA, độ phân giải, FPS mục tiêu, thời lượng, số lượt, p50/p95/p99/max, CPU/GPU, GC, bộ nhớ, nhiệt. Không tự đổi lực để nâng FPS. |
| Hồi quy | Chạy lại C10 → C11, C20 → C21 và các phòng dùng chung cơ quan. Xác minh khóa cũ ở ngoài chương, Camera Follow, Replay, mốc hồi, XP và vé. |

Các điều kiện trên là tiêu chí, chưa phải biên bản đạt. [Kết quả thử và các giới hạn](../../../Verification/PetFreeGlass/README.md) ghi riêng theo build. Bài kiểm tra cơ quan độc lập trong [LifeFreeMotionProof](../../../../Studies/PetLife/Assets/LifeFreeMotionProof.cs) dùng cảnh PhysX riêng. Bài này không thể thay thế một lượt giải phòng.

## Tài liệu gốc

[Mẫu hồ sơ](../LEVEL_TEMPLATE.md) · [Quy tắc thiết kế](../../../COGHE_LEVEL_DESIGN_RULES.md) · [README](../../../../README.md) · [Kiến trúc](../../../VENOM_LEVEL_ARCHITECTURE.md) · [Phong cách](../../../ArtDirection/COghe/STYLE_RULES.md) · [Hiệu năng](../../../COGHE_MOBILE_PERFORMANCE.md).
