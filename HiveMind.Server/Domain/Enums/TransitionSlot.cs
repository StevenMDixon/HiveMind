using System.Text.Json.Serialization;

namespace HiveMind.Server.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TransitionSlot
{
    [UserDefinable]
    InBump,
    [UserDefinable]
    OutBump,
    [UserDefinable]
    Ident,
    [UserDefinable]
    Commercial =3,
    [UserDefinable]
    Filler,
    [UserDefinable]
    Promo,
    BlockIntro = 6,
    BlockOutro,
    ShowIntro,
    [UserDefinable]
    Bump,
    [UserDefinable]
    UpNext,
    Media,
    CutFiller,
    ShowOutro
}


[AttributeUsage(AttributeTargets.Field)]
public class UserDefinable(bool userDefinable = true) : Attribute
{
    public bool _userDefinable { get; } = userDefinable;
}
