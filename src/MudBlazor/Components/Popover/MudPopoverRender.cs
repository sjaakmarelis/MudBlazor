// Copyright (c) MudBlazor 2021
// MudBlazor licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace MudBlazor;

/// <summary>
/// The container of one popover in <see cref="MudPopoverProvider"/>. It skips a render of a closed popover whose element did not change.
/// </summary>
/// <remarks>
/// Every render of the component that owns a popover updates its holder, and every popover that is created or removed renders the whole
/// provider. A closed popover only renders its element (id, attributes, class and style), so when none of these changed the render
/// would produce no change in the browser. A page with many closed popovers (menus, selects, data grid filters) saves that work.
/// </remarks>
internal sealed class MudPopoverRender : MudRender
{
    private bool _renderedOpen;
    private string? _renderedClass;
    private string? _renderedStyle;
    private KeyValuePair<string, object?>[] _renderedAttributes = [];

    /// <summary>
    /// The popover this container renders.
    /// </summary>
    [Parameter]
    public IMudPopoverHolder? Holder { get; set; }

    /// <inheritdoc />
    protected override bool ShouldRender()
    {
        if (Holder is null || Holder.ShowContent || _renderedOpen)
        {
            return true;
        }

        return Holder.Class != _renderedClass || Holder.Style != _renderedStyle || !SameAttributes(Holder.UserAttributes);
    }

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        if (Holder is not null)
        {
            _renderedOpen = Holder.ShowContent;
            _renderedClass = Holder.Class;
            _renderedStyle = Holder.Style;
            // A copy: the owner may change its dictionary in place
            _renderedAttributes = Holder.UserAttributes.ToArray();
        }

        base.BuildRenderTree(builder);
    }

    private bool SameAttributes(Dictionary<string, object?> attributes)
    {
        if (attributes.Count != _renderedAttributes.Length)
        {
            return false;
        }

        foreach (var (key, value) in _renderedAttributes)
        {
            if (!attributes.TryGetValue(key, out var current) || !Equals(current, value))
            {
                return false;
            }
        }

        return true;
    }
}
