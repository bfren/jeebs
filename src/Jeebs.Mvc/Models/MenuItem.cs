// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using RndF;

namespace Jeebs.Mvc.Models;

/// <summary>
/// Menu Item.
/// </summary>
public record class MenuItem
{
	/// <summary>
	/// Each menu item needs a unique identifier.
	/// </summary>
	public Guid Id { get; init; } = Rnd.Guid;

	/// <summary>
	/// The text to display in the link.
	/// </summary>
	public string? Text { get; init; }

	/// <summary>
	/// The link description (not currently output by NavMenuTagHelper).
	/// </summary>
	public string? Description { get; init; }

	/// <summary>
	/// The controller to use in the link.
	/// </summary>
	public string Controller { get; init; } = string.Empty;

	/// <summary>
	/// The action to use in the link.
	/// </summary>
	public string Action { get; init; } = "Index";

	/// <summary>
	/// Optional route values to be added to the URL.
	/// </summary>
	public object RouteValues { get; init; } = new();

	/// <summary>
	/// List of child menu items, for hierarchical menus.
	/// </summary>
	public List<MenuItem> Children { get; init; } = [];

	/// <summary>
	/// Whether or not this menu item is a link (not currently used by NavMenuTagHelper, which outputs
	/// every item as a link).
	/// </summary>
	public bool IsLink { get; protected init; } = true;

	/// <summary>
	/// Required user roles (not currently checked when the menu is output).
	/// </summary>
	public string[] Roles { get; init; } = [];

	/// <summary>
	/// Add a child menu item, using action as text
	/// The controller will be set to the same as the parent menu item
	/// </summary>
	/// <param name="action">The action for the link.</param>
	public void AddChild(string action) =>
		AddChild(action, null, null);

	/// <summary>
	/// Add a child menu item, using action as text if text is null
	/// The controller will be set to the same as the parent menu item
	/// </summary>
	/// <param name="action">The action for the link.</param>
	/// <param name="text">The text to display in the link - if null, action will be used instead.</param>
	public void AddChild(string action, string? text) =>
		AddChild(action, text, null);

	/// <summary>
	/// Add a child menu item, using action as text if text is null
	/// The controller will be set to the same as the parent menu item
	/// </summary>
	/// <param name="action">The action for the link.</param>
	/// <param name="text">The text to display in the link - if null, action will be used instead.</param>
	/// <param name="description">If set, will be stored as the menu item's description.</param>
	public void AddChild(string action, string? text, string? description)
	{
		// If the text is empty, use action by default
		if (string.IsNullOrEmpty(text))
		{
			text = action;
		}

		// Add the child item
		Children.Add(new MenuItem
		{
			Controller = Controller,
			Action = action,
			Text = text,
			Description = description,
			RouteValues = RouteValues
		});
	}
}
