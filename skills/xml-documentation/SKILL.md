---
name: xml-documentation
description: Repository-specific guidance for writing or updating C# XML documentation comments. Use whenever adding, changing, or reviewing XML docs for public or protected APIs in this repository.
---

# XML Documentation

## Purpose

Write accurate, concise XML documentation that follows the conventions used by this repository. Documentation must describe the observable API contract and match the implementation; do not copy existing inaccuracies into new or changed docs.

## When to Use

Use this skill whenever adding, changing, or reviewing XML documentation in C# source files, including classes, interfaces, constructors, methods, properties, events, and generic type parameters.

## Core Rules

- Write new XML documentation in English, matching the language used by the source documentation.
- Place `///` comments immediately above the documented declaration.
- Document public APIs and protected members that form part of the documented extension surface.
- Do not add XML documentation comments to test files.
- Do not add XML documentation comments to private methods, properties, or fields.
- Keep descriptions concise, grammatical, and behavior-focused. Describe what callers can rely on, not the internal steps used to implement it.
- Verify every claim against the declaration and implementation. Do not claim that a method throws, returns, or changes state in ways it does not.
- Do not edit generated source files.

## Tags and Formatting

Use the tags that apply to the declaration:

- `<summary>` for the purpose and behavior of a type or member.
- `<typeparam>` for each generic type parameter on a documented type or method.
- `<param>` for each parameter, using `<paramref name="..."/>` when referring to it in prose.
- `<returns>` for non-`void` methods and properties where the returned value needs explanation.
- `<remarks>` for important behavior or constraints that do not fit naturally in the summary.
- `<exception>` for exceptions that the implementation actually throws, and only on the implementation.
- `<value>` for the value represented by a property when its meaning is not obvious from the summary.

Use `<see cref="..."/>` to link to types and members, `<see langword="true"/>`, `<see langword="false"/>`, or `<see langword="null"/>` for C# language keywords, and `<paramref>` or `<typeparamref>` for parameter references. Keep `cref` values valid and fully qualify overloaded members when needed to disambiguate them.

Write complete sentences with consistent punctuation. Escape XML-sensitive characters or use XML documentation tags rather than writing raw markup characters in text.

## Interfaces and Implementations

- Put the general API contract in the interface documentation: purpose, parameters, return behavior, and relevant remarks.
- Do not put `<exception>` tags on interface members. Document thrown exceptions on the concrete implementation, where the validation and throwing behavior can be verified.
- When an implementation fulfills a documented interface or base member, use `/// <inheritdoc/>` to reuse its contract. Add implementation-specific `<exception>` or `<remarks>` tags after `<inheritdoc/>` when needed.
- Do not repeat the full interface summary and parameter documentation on an implementation unless the implementation meaningfully changes the contract.

Example:

```csharp
using System;

public interface IProcessor<T>
{
    /// <summary>Processes the specified value.</summary>
    /// <param name="value">The value to process.</param>
    /// <param name="count">The number of times to process the value.</param>
    void Process(T value, int count);
}

public class Processor<T> : IProcessor<T>
{
    /// <inheritdoc/>
    /// <exception cref="ArgumentOutOfRangeException">When <paramref name="count"/> is less than 1.</exception>
    public void Process(T value, int count)
    {
        if (count < 1)
            throw new ArgumentOutOfRangeException(nameof(count));
    }
}
```

## Documentation Workflow

1. Inspect the declaration, related interface or base member, and implementation before writing documentation.
2. Add or update the interface/type contract, including all applicable parameter and return descriptions.
3. Add `<inheritdoc/>` to implementing or overriding members when appropriate.
4. Add `<exception>` tags to the implementation only, and only for exceptions actually thrown by that member.
5. Review cross-references, parameter names, generic parameter names, punctuation, and behavior statements for accuracy.
6. Build the project when XML documentation changes affect C# source, and resolve relevant documentation or compilation warnings.
