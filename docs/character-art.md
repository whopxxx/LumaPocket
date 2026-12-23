# 口袋伙伴 · 3.4

[角色图鉴](../assets/cast.png) · [全身角色](../assets/portraits.png) · [Q 版角色](../assets/chibi.png) · [动作演示](../assets/duet.gif)

50 位伙伴共用一套选择和保存方式。在「游乐场 → 口袋伙伴 → 形象 → Q 版」的第三排，可以找到潮汐泡芙和白露小龙。「换装」里可以单独换水母伞帽、碧玉龙角、海浪卷、流云长发、泡泡雨衣和玉兰云衫。小龙尾随玉兰云衫一起切换。旧素材编号 800–819 保持原样，新增两位使用 820 和 821。

## 制作说明

[全身角色设定图](../assets/atelier.png) 由内置图像生成工具绘制，用于确定轮廓、颜色和神态。程序运行时用 C# 分层绘制眼睛、嘴、发束、头饰、服装和道具，手肘和膝盖随动作变化。角色图鉴和演示取自程序实际渲染。设计参考了 [AI 拟人形象整理](https://www.uied.cn/posts/922989) 和 [Q 版表情示例](https://www.vgover.com/news/227900) 的头身比例和情绪表现，程序不加载这些网页的图片。

## Character art in 3.4

Tide Puff and Dew Dragon are in row three of **形象 → Q 版 10**. Their hair, headwear and clothes are interchangeable with the rest of the chibi wardrobe. The tail moves with the magnolia coat. Favorites retain their existing IDs, with the newcomers added as 820 and 821.

The built-in image generation tool produced one design sheet. The app renders the 22 articulated characters, 12 pixel characters and 16 pixel creatures in code. The concept sheet is separate from the executable.

<details>
<summary>Concept sheet generation prompt</summary>

```text
Professional 2D anime art director's character reference sheet for twelve ORIGINAL mini mascot chibi companions. Ultra high quality Japanese gacha illustration with enchanting cute expressions, clear anime shapes like collectible LINE emoji dolls and cozy Chinese short-form AI mascot memes. Landscape 4:3 sheet, STRICT 4 columns by 3 rows. Exactly 12 different cute chibi girls. Each standing full-body including shoes and hair, front view, in its own equal square with generous white space between neighbors, none cropped, NO borders, no backgrounds, no text or graphics. Plain white. Exceptionally squishy 1.85-head tall (HUGE round heads, very tiny bodies, short plump arms and legs), playful varied poses. Soft pillowy mochi cheeks, huge expressive sparkling jewel gradient eyes with dramatic dark upper lashes, tiny expressive mouth, warm pink blush, no nose. Luxurious thick voluminous hair with painterly cel-shading and broad luminous streaks, curving locks of hair layered into airy sweeping bangs, fun flicky ahoge. Distinct expressive faces, a few cute deadpan and smug faces. Big simple graphic clothing shapes, puffy long sleeves, flared skirts, bows, smooth fine variable weight colored outlines and pastel highlights. Readable even when tiny. Wholesome and adorable.
Row 1, left to right: 1 periwinkle lilac-haired catgirl, giant lavender cat ears, very long overflowing twin tails, turquoise eyes, mischievous cat smile, tiny dark purple sailor dress, a big gold bell; 2 honey blonde curled hair, round bear buns, sleepy cocoa eyes, lollipop, strawberry pink cream frilly dress; 3 pink hair in a wild side ponytail, red bow, excited laughing expression, strawberry soda and red cafe uniform; 4 navy blue silky long hair with blunt bangs, blue eyes, icy blue kimono with snowflake folding fan, serene.
Row 2: 5 jade green-haired forest elf archer, very long braid, amber determined eyes, green asymmetric cloak; 6 wine red princess with large curls, elegant green eyes, rose hairpiece and a teacup; 7 plum hair high ponytail, cherry blossoms, red kimono swordswoman pouting; 8 midnight indigo hair, giant floppy purple pointy witch hat with star, moon staff and cape, sleepy.
Row 3: 9 fluffy icy white long hair with a tiny golden crown, regal teal-blue dress, sapphire eyes, haughty; 10 peach orange double buns with chunky braids and daisies, adorable green cottage dress with basket of flowers, joy; 11 curly purple hair and lilac eyes, tiny lyre, purple pianist dress with piano key border; 12 short sky blue hair, large white sailor captain hat with anchor, blue sailor coat, a cheeky grin. Keep heads MUCH larger than the bodies. All original, no logos, no text.
```

</details>
