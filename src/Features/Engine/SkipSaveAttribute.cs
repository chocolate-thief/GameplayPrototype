using System;

namespace DataDriveGameplayPrototype.Features.Engine;

[AttributeUsage(AttributeTargets.Struct)]
public sealed class SkipSaveAttribute : Attribute { }
