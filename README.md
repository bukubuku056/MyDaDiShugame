# 打地鼠小游戏

Unity 2D 打地鼠游戏，C# 编写。

## 玩法

- 30秒内用鼠标点击冒出来的地鼠
- 打中一个 +1 分
- 地鼠冒出来 1.5 秒没打中会自动缩回去
- 按 ESC 退出

## 用到的技术

- Animator + Animation Clip（地鼠冒出来和缩回去的动画）
- Animator Trigger（代码控制动画切换）
- AudioSource（打击音效）
- SpriteRenderer（控制地鼠显示和隐藏）
- Canvas + TextMeshPro（分数和倒计时显示）
- OnMouseDown（鼠标点击检测）
- Invoke 延迟调用（动画播完后再隐藏地鼠）
- 单例模式（GameManager）

## 脚本说明

- MoleController.cs — 挂在地鼠上，控制冒出来、缩回去、被打中
- GameManager.cs — 挂在 Canvas 上，控制倒计时、计分、随机出地鼠

## 运行

用 Unity Hub 打开项目，双击 SampleScene 场景，点 Play 运行。
