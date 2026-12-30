using System;
using UnityEngine;

public interface ISwimModule
{
    void EnterWater(float surfaceY, float enterSpeedX);
    void ExitWater();
    public void SetMoveDirection(Vector2 moveDirection);
    public void ExitSurface();
    public void EnterRunWater(float moveDir, float runSpeed);
    void StartSpin();
    bool IsInWater { get; }
    bool IsOnSurface { get; }
    bool IsSpinning { get; }
    public Vector2 MoveDirection { get; }
    WaterTilemap Water { get; }
    event Action OnEnterWater;
    event Action OnExitWater;
    public event Action OnEnterSurface;
    public event Action OnExitSurface;
    event Action OnSpinEnd;
    event Action<Vector2> OnDashStart;
    public event Action<float> OnSurfaceJump;
}
