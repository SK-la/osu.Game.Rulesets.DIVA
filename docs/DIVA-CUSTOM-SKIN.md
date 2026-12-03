# DIVA 自定义皮肤

DIVA 规则集可以从游戏数据目录中的 `EzResources/Diva/Skins` 读取自定义贴图。自定义文件按模板中的 DIVA
贴图键命名；只放需要替换的文件即可，其他贴图仍使用规则集内置资源或游戏现有纹理。

## 目录位置

在游戏数据目录下创建以下目录。若目录不存在，规则集会在启动 DIVA 游戏或编辑器时自动创建：

```text
EzResources/
└── Diva/
    └── Skins/
```

把贴图按下文列出的相对路径放在 `Skins` 目录中。例如，`CircleStat.png` 应放在 `EzResources/Diva/Skins/CircleStat.png`。

这是一个全局 DIVA 覆盖目录，目前没有多套皮肤的选择界面。游戏和 DIVA 编辑器都会使用这套贴图。

## 贴图名称

贴图键和动画帧数量的唯一清单是 [DivaSkinTextureTemplate.json](../osu.Game.Rulesets.Diva/Resources/DivaSkinTextureTemplate.json)
。JSON 中的路径是不带扩展名的纹理键。推荐使用 PNG；纹理加载器也接受 JPG、GIF、TIF/TIFF 和 SVG。请保留下表中的目录、拼写和大小写，以确保各平台都能找到文件。

### 音符

每个名称都支持 `Stat`（静止目标）和 `Move`（飞入音符）两种后缀。

| 类别        | 文件名示例                                               | 按键名称                                |
|-------------|----------------------------------------------------------|-----------------------------------------|
| 图形键      | `CircleStat.png`、`CircleMove.png`                       | `Circle`、`Square`、`Cross`、`Triangle` |
| Xbox 图形键 | `XB/CircleStat.png`、`XB/CircleMove.png`                 | `Circle`、`Square`、`Cross`、`Triangle` |
| 方向键      | `Doubles/CircleStat.png`、`Doubles/CircleMove.png`       | `Circle`、`Square`、`Cross`、`Triangle` |
| Xbox 方向键 | `Doubles/XB/CircleStat.png`、`Doubles/XB/CircleMove.png` | `Circle`、`Square`、`Cross`、`Triangle` |

方向键沿用现有文件名映射：`Right` 使用 `Circle`，`Left` 使用 `Square`，`Down` 使用 `Cross`，`Up` 使用 `Triangle`
。例如，要替换左方向键静止贴图，应使用 `Doubles/SquareStat.png`。

### 指针和判定特效

| 资源               | 文件名                                                               |
|--------------------|----------------------------------------------------------------------|
| 飞入音符的手部指针 | `hand.png`                                                           |
| 普通判定动画       | `HitExplosion/hit-normal-0.png` 至 `HitExplosion/hit-normal-8.png`   |
| Great 判定动画     | `HitExplosion/hit-great-0.png` 至 `HitExplosion/hit-great-8.png`     |
| Perfect 判定动画   | `HitExplosion/hit-perfect-0.png` 至 `HitExplosion/hit-perfect-9.png` |

### ProjectDIVA 粒子

| 资源         | 文件名                           |
|--------------|----------------------------------|
| 火焰         | `ProjectDiva/flame.png`          |
| 星星粒子     | `ProjectDiva/particle_star.png`  |
| 五角星粒子   | `ProjectDiva/particle_5star.png` |
| 替代星星粒子 | `ProjectDiva/particle_star2.png` |
| 方块粒子     | `ProjectDiva/block.png`          |

## 最小示例

只替换圆形图形键、普通判定动画第一帧和火焰时，目录如下：

```text
EzResources/
└── Diva/
    └── Skins/
        ├── CircleStat.png
        ├── HitExplosion/
        │   └── hit-normal-0.png
        └── ProjectDiva/
            └── flame.png
```

部分替换是受支持的。例如，只提供 `hit-normal-0.png` 时，其余普通判定动画帧会继续使用内置贴图。

## 注意事项

- 使用这里列出的 DIVA 贴图键名；不会把 osu! 标准皮肤中的 `hitcircle.png`、`approachcircle.png` 等名称自动转换成 DIVA 贴图。
- 只替换已列出的贴图键。未知名称不会被 DIVA 纹理加载器用作自定义覆盖。
- 静止音符、飞入音符以及动画帧分别加载，替换其中一种不会自动替换另一种。
- 更新正在使用的文件后，请重新进入 DIVA 游戏或关闭并重新打开编辑器。完全重启客户端可以确保清除旧纹理缓存。
- 自定义贴图缺失或未提供时，会按顺序回退到 DIVA 规则集内置纹理，再回退到游戏的通用纹理。
- 规则集选择界面中的 DIVA 图标不属于本模板的覆盖范围。
