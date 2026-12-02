using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AffiliaterailCom.Core.Extensions;
using AffiliaterailCom.Core.Models;

namespace AffiliaterailCom.Models.AnyOf;

/// <summary>
/// A comparison <c>{ field, op, value }</c> or a group <c>{ all: [...] }</c>, <c>{ any: [...] }</c>, <c>{ not: ... }</c>. Numeric ranges are inclusive.
/// </summary>
[JsonConverter(typeof(Condition4Converter))]
public record Condition4
{
    private readonly Optional<Condition> _conditionValue;

    private readonly Optional<Condition1> _condition1Value;

    private readonly Optional<Condition2> _condition2Value;

    private readonly Optional<Condition3> _condition3Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private Condition4(Optional<Condition> conditionValue,
        Optional<Condition1> condition1Value,
        Optional<Condition2> condition2Value,
        Optional<Condition3> condition3Value,
        Optional<UnknownArm> unknownValue)
    {
        _conditionValue = conditionValue;
        _condition1Value = condition1Value;
        _condition2Value = condition2Value;
        _condition3Value = condition3Value;
        _unknownValue = unknownValue;
    }

    public static Condition4 Condition(Condition value) =>
        new(Optional<Condition>.Some(value), default, default, default, default);

    public static Condition4 Condition1(Condition1 value) =>
        new(default, Optional<Condition1>.Some(value), default, default, default);

    public static Condition4 Condition2(Condition2 value) =>
        new(default, default, Optional<Condition2>.Some(value), default, default);

    public static Condition4 Condition3(Condition3 value) =>
        new(default, default, default, Optional<Condition3>.Some(value), default);

    internal static Condition4 Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCondition([NotNullWhen(true)] out Condition? value) => _conditionValue.TryGetValue(out value);

    public bool TryGetCondition1([NotNullWhen(true)] out Condition1? value) => _condition1Value.TryGetValue(out value);

    public bool TryGetCondition2([NotNullWhen(true)] out Condition2? value) => _condition2Value.TryGetValue(out value);

    public bool TryGetCondition3([NotNullWhen(true)] out Condition3? value) => _condition3Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Condition4(Condition value) => Condition(value);

    public static implicit operator Condition4(Condition1 value) => Condition1(value);

    public static implicit operator Condition4(Condition2 value) => Condition2(value);

    public static implicit operator Condition4(Condition3 value) => Condition3(value);

    public TResult Match<TResult>(Func<Condition, TResult> onCondition,
        Func<Condition1, TResult> onCondition1,
        Func<Condition2, TResult> onCondition2,
        Func<Condition3, TResult> onCondition3,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCondition(out var conditionValue) => onCondition(conditionValue),
            _ when TryGetCondition1(out var condition1Value) => onCondition1(condition1Value),
            _ when TryGetCondition2(out var condition2Value) => onCondition2(condition2Value),
            _ when TryGetCondition3(out var condition3Value) => onCondition3(condition3Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Condition4)} holds no value.")
        };

    public void Match(Action<Condition> onCondition,
        Action<Condition1> onCondition1,
        Action<Condition2> onCondition2,
        Action<Condition3> onCondition3,
        Action<JsonElement> otherwise)
    {
        if (TryGetCondition(out var conditionValue)) onCondition(conditionValue);
        else if (TryGetCondition1(out var condition1Value)) onCondition1(condition1Value);
        else if (TryGetCondition2(out var condition2Value)) onCondition2(condition2Value);
        else if (TryGetCondition3(out var condition3Value)) onCondition3(condition3Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Condition4)} holds no value.");
    }
}

file sealed class Condition4Converter : JsonConverter<Condition4>
{
    public override Condition4 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Condition>(root, options, out var conditionValue))
        {
            return Condition4.Condition(conditionValue);
        }
        if (JsonSerializer.TryDeserialize<Condition1>(root, options, out var condition1Value))
        {
            return Condition4.Condition1(condition1Value);
        }
        if (JsonSerializer.TryDeserialize<Condition2>(root, options, out var condition2Value))
        {
            return Condition4.Condition2(condition2Value);
        }
        if (JsonSerializer.TryDeserialize<Condition3>(root, options, out var condition3Value))
        {
            return Condition4.Condition3(condition3Value);
        }
        return Condition4.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Condition4 value, JsonSerializerOptions options)
    {
        if (value.TryGetCondition(out var conditionValue))
        {
            JsonSerializer.Serialize(writer, conditionValue, options);
        }
        else if (value.TryGetCondition1(out var condition1Value))
        {
            JsonSerializer.Serialize(writer, condition1Value, options);
        }
        else if (value.TryGetCondition2(out var condition2Value))
        {
            JsonSerializer.Serialize(writer, condition2Value, options);
        }
        else if (value.TryGetCondition3(out var condition3Value))
        {
            JsonSerializer.Serialize(writer, condition3Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Condition4)} contains no valid value to serialize.");
        }
    }
}
