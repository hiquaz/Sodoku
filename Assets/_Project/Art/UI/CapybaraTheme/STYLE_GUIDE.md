# Capybara Puzzle UI — Style Guide

Tài liệu này là nguồn chuẩn khi tạo thêm UI và character asset. Khi dùng AI khác, hãy gửi toàn bộ phần **Master Prompt**, **Asset Prompt Template** và **Negative Prompt**, đồng thời đính kèm 1–3 PNG hiện có làm style reference.

## 1. Art direction

- Thể loại: polished casual mobile puzzle game UI.
- Cảm giác: ấm áp, sáng, thư giãn, thân thiện, rõ ràng khi chơi trên điện thoại.
- Chủ đề: căn phòng buổi sáng ấm áp với capybara và điểm nhấn thực vật/cam nhỏ.
- Medium: minh họa 2D mềm, hơi glossy, bo tròn, có bevel nhẹ và highlight sạch.
- Không photorealistic, không flat vector hoàn toàn, không 3D render nặng.
- Không mô phỏng thương hiệu, game hoặc IP có sẵn.

## 2. Visual language

### Shapes

- Tất cả panel, button và tile dùng góc bo tròn lớn.
- Silhouette đơn giản, dễ đọc ở kích thước mobile.
- Border gồm 2 lớp nhẹ: viền sáng phía trong và viền caramel/peach phía ngoài.
- Shadow mềm, ngắn và sát vật thể; không dùng bóng đen mạnh.
- Button có cảm giác nổi nhẹ, mép dưới đậm hơn để thể hiện khả năng nhấn.

### Materials

- Panel: kem ngà, hơi giống nhựa mờ hoặc bánh quy phủ men.
- Button: glossy vừa phải, highlight lớn ở phía trên.
- Icon: highlight gọn, outline đậm hơn body một chút.
- Character: lông mềm được đơn giản hóa; không đi sâu vào texture photorealistic.

### Color palette

| Role | Hex tham khảo |
|---|---|
| Background warm cream | `#FADCB8` |
| Panel ivory | `#FFF1D5` |
| Panel highlight | `#FFF9E9` |
| Peach border | `#F2A05F` |
| Caramel outline | `#A85A25` |
| Dark brown text | `#59301C` |
| Coral home/button | `#FF704D` |
| Sky blue settings | `#38B7EE` |
| Mint hint button | `#55E58A` |
| Deep green button rim | `#078E50` |
| Golden star/progress | `#FFA60F` |
| Heart red | `#F9343F` |
| Cross slate blue | `#5479B8` |

Màu có thể lệch nhẹ theo ánh sáng nhưng không chuyển sang neon, pastel bạc màu hoặc dark theme.

## 3. Capybara character rules

- Phải đọc rõ là capybara: đầu tròn rộng, tai tròn nhỏ, mắt đen nhỏ, mõm lớn và tù màu nâu đậm.
- Không tai nhọn, không tai mèo, không râu mèo, không dấu chân mèo.
- Fur palette: tan, cinnamon, medium brown; mõm luôn tối hơn mặt.
- Má hồng nhẹ; biểu cảm hiền, vui hoặc thư giãn.
- Variant accessory nhỏ: cam, lá, hoa, khăn mint, mũ ngủ xanh, nơ hồng.
- Accessory không được che silhouette hoặc làm character khó đọc trong tile.
- Mỗi board sprite là một đầu capybara riêng, nhìn thẳng, bố cục centered.

## 4. Gameplay UI hierarchy

Thiết kế chuẩn portrait `1080 × 1920`:

1. Header: Home — `LEVEL 12` — Settings.
2. Status panel:
   - Current score.
   - Một score progress bar.
   - Ba star milestone có số điểm bên dưới.
   - Đúng 3 heart; không cần chữ `MISTAKES 0/3`.
3. Board 7 × 7:
   - Không row clue, không column clue.
   - Blank tile, capybara tile hoặc dấu X.
4. Combo:
   - Text `COMBO x4`.
   - Một thanh năng lượng orange/gold đơn giản.
   - Không reward ladder, không phương trình điểm, không hộp quà.
5. Bottom action:
   - Chỉ một button `HINT 3/5`.
   - Không Undo, không Redo.

## 5. Master Prompt

Copy nguyên khối này khi yêu cầu AI thiết kế màn hình hoặc mở rộng style:

```text
Create a production-quality portrait UI for an original casual mobile capybara puzzle game at 1080x1920.

Art direction: warm sunny cozy-room atmosphere; polished soft 2D casual-game illustration; cream, peach, caramel and mint palette; large rounded shapes; subtle bevels; clean inner highlights; soft close shadows; friendly, readable and realistically implementable in Unity uGUI. The style should feel warm and premium but not imitate any existing game, studio or known IP.

Shape language: generously rounded panels and buttons, ivory centers, thin white inner rims, peach/caramel outer outlines, restrained glossy highlights, short soft shadows. Use dark chocolate-brown typography with strong mobile readability.

Character design: original front-facing capybara heads with broad rounded tan-brown faces, tiny round ears, small black eyes, large blunt dark-brown muzzles and subtle cheek blush. Capybaras may use small botanical or cozy accessories such as an orange, leaf, flower, mint scarf, blue sleeping cap or pink bow. They must never have pointed cat ears, cat whiskers or feline traits.

Gameplay hierarchy: Home, centered LEVEL 12, Settings; score progress with three labeled star milestones; exactly three filled red hearts and no mistake label; exact 7x7 board with blank tiles, capybara tiles and slate-blue X marks; no row or column clue numbers; COMBO x4 with one orange-gold energy bar; one centered green HINT 3/5 button; no Undo, no Redo, no gift box.

Maintain generous portrait safe margins, consistent corner radii, accessible touch targets, clear visual hierarchy, crisp edges and cohesive lighting.
```

## 6. Asset Prompt Template

Dùng template này khi tạo **một PNG sprite riêng**:

```text
Use case: background-extraction
Asset type: individual Unity UI sprite PNG

Primary request: [ONE ASSET ONLY], matching the Capybara Puzzle warm cream-peach casual mobile UI style. Use soft polished 2D rendering, rounded silhouette, restrained glossy highlight, warm outline and a short close shadow confined to the object.

Composition: exactly one centered asset, fully visible, generous padding, suitable for Unity UI.

Background: genuinely transparent alpha outside the asset silhouette. Do not draw a checkerboard, white background, colored tile, frame or backdrop unless the requested asset itself is a frame.

Constraints: no text unless explicitly requested; no logo; no watermark; no extra objects; preserve the established palette and lighting.
```

Sau khi generate phải kiểm tra alpha ở bốn góc đều bằng `0`. Nếu AI raster checkerboard vào ảnh thì asset không hợp lệ.

## 7. Negative Prompt

```text
Avoid cats, pointed feline ears, cat whiskers, paw prints, famous-IP resemblance, copied game UI, photorealism, heavy 3D rendering, dark theme, neon colors, excessive gradients, hard black shadows, sharp rectangular corners, thin unreadable text, clutter, tiny touch targets, row clues, column clues, Undo, Redo, gift boxes, extra buttons, fake checkerboard transparency, white raster background, multiple assets in one file, logos and watermarks.
```

## 8. Export rules

- Sprite format: PNG RGBA with genuine transparent background.
- One asset per file; không dùng sprite sheet do AI tự sắp xếp.
- Character/icon source nên là square canvas, có padding trong suốt.
- Frame/button giữ đúng aspect ratio dự kiến sử dụng.
- Unity import:
  - Texture Type: `Sprite (2D and UI)`.
  - Sprite Mode: `Single`.
  - Alpha Is Transparency: enabled.
  - Mip Maps: disabled.
  - Compression: None trong giai đoạn UI review.
- Scene reference resolution: `1080 × 1920`, portrait.

## 9. Current reference assets

Các reference quan trọng trong thư mục `Sprites/`:

- `tile_blank.png`
- `frame_board.png`
- `panel_status.png`
- `panel_combo.png`
- `button_hint_base.png`
- `icon_heart.png`
- `icon_star_filled.png`
- `icon_cross.png`
- `capybara_default.png`
- `capybara_leaf.png`
- `capybara_flower.png`
- `capybara_sleepcap.png`

Khi chuyển sang AI khác, nên đính kèm ít nhất `tile_blank.png`, `button_hint_base.png` và `capybara_default.png` để khóa material, palette và character proportions.
