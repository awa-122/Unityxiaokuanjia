/// <summary>
/// 事件名集中管理：EventCenter 是按名字找事件的，名字写错不会报错、只是没反应
/// </summary>
public static class BagEvents
{
    /// <summary>数据变了：Model 发，View 听</summary>
    public const string DataChanged = "背包_数据变化";
}