# Đèn vực sâu · kiểm tra trong Unity Player

16/12/2026 · [Mở bảng đối chiếu](review.html) · [Xem chuyển động](abyss.mp4) · [Dựng lại](../../../Studies/Abyss/README.md) · [Thiết kế](../../../PLANS/pet-life/ABYSS.md)

## Phạm vi

Bản chạy thử riêng cho macOS, bundle `house.suri.coghe.abysslab`, Unity 6000.3.19f1, Metal. Khi mở app, E3 đang ôm táo. Các phím 1/2/3 chọn nhanh E0/E3/E9 để kiểm tra trực tiếp. Chuyển kỳ sẽ đặt lại tư thế. Ba hình thái được dựng thủ công cho một cá thể. Chưa có tiến trình nuôi, lưu kỷ niệm, sinh gene hay quá trình lột xác giữa các mốc.

## Kết quả thao tác

Kịch bản chạy trong Player ở 720 × 1260, thời gian mô phỏng cố định 30 khung/giây, dùng toạ độ màn hình đi qua cùng hàm nhận nút, nhấn, kéo và thả của ứng dụng. Lưu 29 ảnh ở Artifacts/AbyssRuns/final, chọn 15 ảnh để so trong bảng. Các thao tác được tự động hoá từ bộ điều khiển trong Unity. Phần kiểm tra này không mô phỏng riêng tín hiệu bàn di chuột của macOS.

- Cả ba mốc giữ một nhóm 32 hạt xuyên suốt lượt kéo thường, kéo ra ngoài vùng hiển thị, thả và ép xuống. Không có giá trị vị trí vô hạn hoặc mất liên kết toàn thân. Khoảng hở nhỏ nhất đo ở đáy hạt là 0,05 mm trong không gian vật lý. Không có bài kiểm tra va chạm giữa tất cả các chi trang trí.
- Sau cú kéo chéo, hạt xa nhất đi 0,762 / 0,717 / 0,735 đơn vị hiển thị ở E0 / E3 / E9. Sau 25 khung kể từ khi thả, sai lệch lớn nhất so với vị trí ban đầu còn 0,058 / 0,062 / 0,064 đơn vị. Đường kính lõi lúc nghỉ khoảng 1,68 đơn vị. Đây là số đo hạt, không phải tỉ lệ giống tranh.
- E0 vươn tua và để lại dấu chạm. E3 kéo được râu, đưa táo tới miệng. E9 kéo râu, khép được vây, thu tua. Kích hoạt ăn thêm một lần trong lúc đang ăn vẫn chỉ ghi nhận một lần ngoạm. X-ray, đổi số điểm trên cùng hình thái và trở lại cấu hình đầy đủ đều qua kiểm tra.
- Cạnh sáng, màng vây, hàm và hai đèn phản ứng với chuyển động. So với tranh, nếp da và phản chiếu còn đơn giản, ánh phản chiếu trên bàn tính gần đúng. Mặt bàn và COghe là hình học 3D, phông xa là ảnh tĩnh với tia sáng và bong bóng do shader tạo.

## Số đo hiệu năng

Giới hạn 60 FPS ở 480 × 840 trên Mac M5, tắt tiếng khi đo. Dùng chênh lệch thời gian thực giữa hai lần cập nhật Player sau khi bỏ 120 khung đầu, lấy 400 khung mỗi cấu hình. Lượt đo không chụp ảnh. Có kéo, thả, ăn, co vây ở E9 và các khoảng nghỉ. Nhịp khung gồm cả thời gian chờ. Dữ liệu không tách CPU/GPU và không chứng minh ngân sách nào chạy nhanh hơn trên điện thoại.

| Hình thái | Lõi + phụ | FPS | P95 (ms) | Số khung trên 33 ms |
|---|---|---|---|---|
| E0 | 32 + 0 | 59,56 | 17,248 | 0 |
| E3 | 32 + 16 | 59,56 | 17,199 | 0 |
| E3 | 32 + 0 | 59,84 | 16,882 | 0 |
| E9 | 32 + 32 | 59,83 | 16,879 | 0 |
| E9 | 32 + 16 | 59,71 | 16,983 | 0 |

Đo thêm ở kích thước mở bản thử **900 × 1576**, cùng điều kiện, với cấu hình đầy đủ. E0, E3 và E9 đều đạt 59,70 FPS, P95 lần lượt là 17,106 / 17,059 / 17,033 ms. Khung dài nhất là 25,33 ms.

Hai cấu hình đều gần giới hạn 60 FPS trên máy này. Giữ E3 ở 48 điểm và E9 ở 64 để kéo được từng phần. Cần đo lại khi có bản chạy trên thiết bị di động.

<details><summary>Kết quả từ Unity Player</summary>

```text
ABYSS_PERF E0 warm=120 n=400 seconds=6.716 fps=59.56 avgMs=16.790 p50=16.680 p95=17.248 p99=17.740 worst=24.031 over20=3 over33=0
ABYSS_QA E0 finite=True nodes=32+0 maxGroups=1 bonds=156-157 peakBond=1.440 maxChain=1.000 floorMm=0.050 drag=True displacement=0.809 residual=0.0353 lure=visual released=True bites=1
ABYSS_PERF E3 warm=120 n=400 seconds=6.716 fps=59.56 avgMs=16.789 p50=16.684 p95=17.199 p99=17.695 worst=24.026 over20=3 over33=0
ABYSS_QA E3 finite=True nodes=32+16 maxGroups=1 bonds=156-156 peakBond=1.377 maxChain=1.000 floorMm=0.050 drag=True displacement=0.764 residual=0.0399 lure=True released=True bites=1
ABYSS_PERF E9 warm=120 n=400 seconds=6.686 fps=59.83 avgMs=16.714 p50=16.675 p95=16.879 p99=17.147 worst=26.502 over20=1 over33=0
ABYSS_QA E9 finite=True nodes=32+32 maxGroups=1 bonds=156-156 peakBond=1.395 maxChain=1.000 floorMm=0.050 drag=True displacement=0.778 residual=0.0392 lure=True released=True bites=1
ABYSS_PERF E3 warm=120 n=400 seconds=6.685 fps=59.84 avgMs=16.712 p50=16.672 p95=16.882 p99=17.510 worst=23.646 over20=1 over33=0
ABYSS_QA E3 finite=True nodes=32+0 maxGroups=1 bonds=156-157 peakBond=1.383 maxChain=1.000 floorMm=0.050 drag=True displacement=0.762 residual=0.0395 lure=False released=True bites=1
ABYSS_PERF E9 warm=120 n=400 seconds=6.700 fps=59.71 avgMs=16.749 p50=16.678 p95=16.983 p99=17.432 worst=25.523 over20=2 over33=0
ABYSS_QA E9 finite=True nodes=32+16 maxGroups=1 bonds=156-156 peakBond=1.399 maxChain=1.000 floorMm=0.050 drag=True displacement=0.770 residual=0.0394 lure=True released=True bites=1
```

</details>

<details><summary>Lượt đo 900 × 1576</summary>

```text
ABYSS_PROOF mode=perf screen=900x1576 cap=60 captureHz=0 fixed=0.008333
ABYSS_PERF E0 warm=120 n=400 seconds=6.700 fps=59.70 avgMs=16.749 p50=16.674 p95=17.106 p99=17.580 worst=23.628 over20=2 over33=0
ABYSS_QA E0 finite=True nodes=32+0 maxGroups=1 bonds=156-157 peakBond=1.440 maxChain=1.000 floorMm=0.050 drag=True displacement=0.809 residual=0.0361 lure=visual released=True bites=1
ABYSS_PERF E3 warm=120 n=400 seconds=6.700 fps=59.70 avgMs=16.750 p50=16.673 p95=17.059 p99=17.640 worst=24.519 over20=2 over33=0
ABYSS_QA E3 finite=True nodes=32+16 maxGroups=1 bonds=156-156 peakBond=1.376 maxChain=1.000 floorMm=0.050 drag=True displacement=0.769 residual=0.0396 lure=True released=True bites=1
ABYSS_PERF E9 warm=120 n=400 seconds=6.700 fps=59.70 avgMs=16.750 p50=16.672 p95=17.033 p99=17.379 worst=25.330 over20=2 over33=0
ABYSS_QA E9 finite=True nodes=32+32 maxGroups=1 bonds=156-156 peakBond=1.396 maxChain=1.000 floorMm=0.050 drag=True displacement=0.777 residual=0.0392 lure=True released=True bites=1
ABYSS_PROOF_DONE errors=0 screenshots=0
```

</details>
