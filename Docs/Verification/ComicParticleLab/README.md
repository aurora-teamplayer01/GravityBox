# COghe · Particle Lab trên macOS

Bản thử của nhánh `codex/coghe-pet-evolution`, tách riêng khỏi bản Comic ban đầu và các màn thoát hộp. Chưa chốt mỹ thuật để áp dụng vào game phát hành.

[So sánh ảnh chụp Unity](review.html) · [Video](particles.mp4) · [Bản Comic trước](../ComicPet3D/review.html) · [Kế hoạch nuôi pet](../../../PLANS/COGHE_PET_EVOLUTION_PLAN.md)

## Chơi thử

Mở `Builds/ComicPet/Alien Pet Particle Lab.app`. Cửa sổ mới có hàng bốn nút nhỏ ngay trên thanh chăm sóc. Bản cũ `Alien Pet Comic.app` không có hàng này.

| Thao tác | Kết quả |
| --- | --- |
| Kéo vào trán, má hoặc thân | Giữ một cụm hạt ngay tại điểm chạm. Kéo ngang, lên trên hoặc ép xuống rồi buông để thử đàn hồi. Đưa chuột khỏi thân vẫn giữ được. |
| Nút số hoặc phím 1, 2, 3 | Lần lượt 32 hạt lõi, thêm 4 nhánh mỗi nhánh 4 hạt, hoặc 8 nhánh mỗi nhánh 4 hạt. E chuyển sang mức kế tiếp. |
| Nút xúc xắc hoặc N | Thay mã tạo dáng. Khi đang ở mức 32 sẽ chuyển lên 48 để thấy phần mới. Bốn họ chính gồm sừng, vây, tua san hô và gai. Các lần sau có trộn họ. |
| Nút ba chấm nối hoặc X | Xem các hạt và một phần liên kết. Hạt vàng và xanh thuộc cơ thể. Hạt hồng thuộc phần mọc thêm. Có thể kéo cả ở chế độ này. |
| Kéo đầu vây hoặc tua | Hạt gần tay nhất bị kéo. Lực truyền về thân theo vùng neo. Buông để xem chuyển động theo quán tính. |
| Mũi tên vòng hoặc R | Đưa hạt về điểm xuất phát, giữ mã và mức hình thể. |
| Táo, bọt, mặt trời, trăng | Chọn táo để gọi đồ ăn sau khi tiến hoá. Kéo táo vào miệng. Các nút còn lại giữ nguyên chức năng minh hoạ từ bản Comic đầu. |
| Kéo phần nền | Xoay camera. |
| Nắm đấm hoặc T | Thử đẩy khối bằng cách giữ và nhả trong vùng xanh. Bài này chỉ hiện phần lõi để kiểm tra hoạt ảnh gồng và nảy. Nhấn T lần nữa để về bếp. |

## Cách dựng và giới hạn

- **CORE-32** dùng lại [CohesiveOrganism](../../../Assets/_Game/Venom/Runtime/CohesiveOrganism.cs) nguyên bản với 32 Rigidbody ở 120 Hz, trọng lực, lò xo, độ nhớt, liên kết dẻo và các va chạm. [Bộ điều khiển phòng](../../../Assets/ComicPet/ParticleBody.cs) dùng lực hồi về dáng nghỉ, lực kéo cục bộ và phản lực bàn. Hướng kéo trực tiếp trong bếp khác với bắn ná ở các màn S1–S20.
- **INK-32** dùng [lớp da](../../../Assets/ComicPet/ParticleMantle.cs) tính lại theo vị trí 32 tâm hạt. Hình chiếu theo mỗi hướng chọn các hạt sát ngoài để tạo độ cong. Vùng mắt và miệng có bề mặt trơn hơn, co giãn theo thân. Lớp da dày liên tục này chưa thể hiện được lỗ xuyên, hõm sâu, tách khối hay nhập khối. Râu và chân bệt vẫn là chi tiết đồ hoạ.
- **EVO-16 / EVO-32** dùng [các chuỗi hạt phụ](../../../Assets/ComicPet/EvolutionFronds.cs) có quán tính, ràng buộc chiều dài, hướng mọc và tiếp xúc với bàn. Chúng chưa có va chạm lẫn nhau và chưa tham gia kiểm tra thắng màn. Con số 64 là tổng 32 hạt lõi cộng 32 hạt phụ. Quy tắc 32 hạt trong campaign được giữ nguyên.
- **LAB-HUD** bổ sung bốn nút trong phòng bếp của [scene thử](../../../Assets/ComicPet/ParticleStudy.unity). [Dựng lại](../../../Tools/build_comic_pet_study.py) bằng lệnh `python3 Tools/build_comic_pet_study.py --particles` ở gốc dự án. Dùng bản Unity ghi trong ProjectVersion.txt và module macOS. Script đưa các assembly gốc, thiết lập vật lý và Mobile URP vào dự án tạm để dựng riêng bản Mac.
- Thay mã cho kết quả có thể lặp lại. Các dáng đầu dùng mã 480, 581, 682, 783. Ví dụ mã 884, 985 và 1086 trộn các phần của hai họ. Chưa có hệ gen theo chỉ số chăm sóc, tiến hoá lâu dài, lưu cá thể hoặc đảm bảo duy nhất giữa người chơi.

## Kết quả kiểm tra

Mac M5, Metal, Unity 6000.3.19f1 và Mobile URP. Đặt mục tiêu 60 FPS. Chạy 120 khung làm nóng trước khi đo, lấy 400 mẫu cho mỗi mức ở cửa sổ 450 × 800. Kéo và thả lặp lại, không ghi hình trong lượt đo. Đây là thời gian mỗi khung từ Time.unscaledDeltaTime tính cả chờ khung. Tris tính theo MeshFilter đang hoạt động ở khung mẫu, chưa trừ phần ẩn và không bao gồm HUD. Các mức dùng hình thể khác nhau nên số tam giác có thể giảm khi thay vây gốc bằng các nhánh.

| Hạt | Tris | FPS TB | P50 ms | P95 ms | P99 ms | Đỉnh ms | Khung >33,33 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 32 | 54804 | 59.83 | 16.67 | 16.86 | 17.57 | 20.42 | 0 |
| 48 | 54204 | 59.57 | 16.67 | 17.28 | 17.59 | 29.60 | 0 |
| 64 | 57404 | 59.80 | 16.67 | 16.97 | 17.57 | 19.63 | 0 |

- [Cửa sổ 360 × 806](tall.png), 450 × 800 và [600 × 800](tablet.png) đều hoàn thành chuỗi thử. Mỗi lượt mô phỏng bốn thao tác kéo thân, một lần kéo đầu tua, một lần ăn, đổi mã và số hạt, xem liên kết, đặt lại, đẩy khối 3/3 rồi trở về bếp. Hệ 32 hạt giữ một nhóm, không phát hiện toạ độ không hữu hạn hoặc hạt lõi lấn xuống bàn trong các mẫu đã ghi. Không có thay đổi trong mã hoặc scene của campaign.
- Kích thước bao hạt theo trục đứng đạt tối đa 1,62 lần lúc nghỉ trong chuỗi trên. Khoảng 0,63 giây sau lần thả đầu, chênh lệch hai bán kính X/Y so với lúc nghỉ là 0,061 đơn vị hình ảnh. Độ dẻo của liên kết cho phép còn khác dáng nghỉ ban đầu.
- [Nhật ký chọn lọc](measurements.txt) · [Mã kiểm thử](../../../Assets/ComicPet/ParticleProof.cs). Kịch bản đưa toạ độ con trỏ qua bộ điều khiển Unity. Bản ghi 375 khung ở 30 hình/giây chỉ minh hoạ phần chơi đầu, không có âm thanh. Bản chạy thật có âm thanh. Chưa kiểm tra iOS/Android.
- Để chạy lại kiểm tra trên bản Mac, mở Terminal ở gốc repo và chạy

```sh
COMIC_PET_CAPTURE="$(mktemp -d)" "Builds/ComicPet/Alien Pet Particle Lab.app/Contents/MacOS/ComicPet" -screen-fullscreen 0 -screen-width 450 -screen-height 800 -logFile /tmp/particle-check.log
grep 'LAB_DONE' /tmp/particle-check.log
```

Thêm biến môi trường `COMIC_PET_PERF=1` để đo thời gian, hoặc `COMIC_PET_VIDEO=1` để lưu chuỗi hình vào thư mục capture. Các tuỳ chọn chỉ chạy khi đặt `COMIC_PET_CAPTURE`.
