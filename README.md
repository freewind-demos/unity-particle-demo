# Unity Particle Demo

## 简介

演示Unity粒子系统的使用。

## 教程

### 播放控制

```csharp
ps.Play();
ps.Stop();
ps.Pause();
ps.Clear();
```

### 模块操作

```csharp
var main = ps.main;
main.startLifetime = 2f;
main.startSpeed = 5f;

var emission = ps.emission;
emission.rateOverTime = 20f;

var shape = ps.shape;
shape.shapeType = ParticleSystemShapeType.Cone;
```
