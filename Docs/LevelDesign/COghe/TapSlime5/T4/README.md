# COghe — Hồ sơ `T4` — `Nảy` (đàn hồi) — **chưa đạt (việc còn chặn), chỉ có bản chẩn đoán**

Nguồn chuẩn: [quy trình và quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md), [bộ Tap Slime 5](../README.md).

## 1. Trạng thái

- **Không có trong thứ tự chơi, không có trong catalog, không có trong bản build.** Bản chẩn đoán (scene, test, probe) ở commit `ced00d05`, đã gỡ khỏi thứ tự ở `7ad9c47d`.
  Builder `PlusT4` vẫn ở `Assets/_Game/Editor/COgheTapSlimeLevels.cs`, không đăng ký.
- Runtime: `COgheSlimeBodyElastic` của Codex (`3c3aa518`, restitution 0,9 trên collider của thân, không cộng lực). Không sửa runtime.
- Người thực hiện / ngày: Claude / 30/11/2026.

## 2. Ý định

COghe đàn hồi: rơi xuống thì nảy lên, chạm được chỗ cao hơn. Bản chẩn đoán: sàn đầu cao 28 cm, mép là máng tím 10° dài 8 cm; thân trôi qua mép, rơi ~26 cm
xuống đệm tím; phía trên đệm là mái hắt trần (đáy −0,17) dẫn sang bờ thấp hơn sàn đầu 13 cm, lỗ thoát trên kính phải sau bờ. Thân thường
về sàn đầu bằng mặt trần của sàn đầu phía trước máng (z < −0,14).

## 3. Số đo (Unity 6000.3.19f1, Mac batch, Editor; probe trong scene, không phải fixture)

| Ca | Kết quả |
| --- | --- |
| Đáp xuống sàn bám được (từ chân dốc trượt) | Không nảy: có đàn hồi 0,12 cm, không 0,45 cm. Lực bò và lực dính bắt thân ngay khi chạm. |
| Rơi tự do ~17 cm xuống đệm trơn | Có đàn hồi 2,4 cm (60 fps) / 2,6 cm (30 fps); không đàn hồi 0,23 / 0,24 cm (dịch tâm khối) |
| Rơi tự do ~30 cm xuống đệm trơn | 8,9 / 7,9 cm; không đàn hồi 0,26 / 0,28 cm |
| `ced00d05`, `TapSlimeT4ReboundMarginAndControl` (60 và 30 fps) | Đàn hồi: 21 / 18 hạt bám mái, hạt cao nhất −0,168 / −0,169. Không đàn hồi: 0 hạt, −0,275 / −0,270; bờ, lỗ, mái đều không tới; tự về sàn đầu. Đạt. |
| `ced00d05`, `TapSlimeT4Reliability` (4 điểm xuất phát × 3 điểm chạm máng) | 12/12 bám được mái |
| `ced00d05`: giải + Retry, Wander, 60/30 fps, vật liệu còn đàn hồi sau Retry | Đạt |
| `ced00d05`, `TapSlimeT4BackHomeThenSolve` | **Hỏng**: thân buông khỏi mái rơi lên đệm trơn và nằm yên; trên mặt trơn không có lực bò nên kẹt |
| `ced00d05`, `TapSlimeT4ExitFromTheStart` | **Hỏng**: lần này lệnh ra lỗ xuống hố bằng mặt bò (thang), không qua máng, không nảy |
| Các biến thể khác cùng ý | Lần đo đầu cùng bố cục: 7/9. Máng có gờ hai đầu: 6/12. Máng 20°: 0/12 (thân rời máng nhanh, chạm mái thoáng qua rồi trượt qua). Đệm nghiêng: 5/12. Đệm ngắn tới mép mái: thân thường dừng dưới mép mái rồi leo lên (đi tắt). |

## 4. Kết luận và đề xuất

Nảy vật lý có thật và lặp lại được khi thân vào máng theo cùng một cách. Nhưng chỗ nó nảy lại phụ thuộc vào cách thân đi tới, và mặt trơn
(cần để nảy) là nơi thân không có lực bò. Tao không dựng được một màn chắc chắn trong vòng này. Đề xuất: thử cách dự phòng trong kế hoạch,
một điểm neo căng–bật do level đặt sẵn (bám, kéo căng, thả). Đó là runtime, thuộc phần Codex. Codex 30/11: hướng này **chưa có runtime và chưa có
ai đang dựng**; nó là ứng viên cần prototype ở vòng T4 sau (giữ thao tác chạm, thấy thân căng rồi thả, có đường huỷ/phục hồi, Retry sạch,
đối chứng không đàn hồi), và cũng chưa tự giải lỗi chọn đường khi chạm lỗ sớm. Không khuyên đổi luật "mặt trơn không có lực bò",
vì các màn kính dựa vào luật đó.
