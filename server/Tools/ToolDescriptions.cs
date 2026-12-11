namespace Infragistics.Wpf.Mcp.Tools;

// Started as verbatim copies of TOOL_DESCRIPTIONS in src/tools/constants.ts. The TS server is
// frozen, so these are now the source of truth and may differ (e.g. GetWpfApiReference).
public static class ToolDescriptions
{
    public const string ListWpfComponents = """
        List Infragistics WPF controls with their canonical XAML namespace URI, recommended xmlns prefix, required NuGet package, and description.

        Call this FIRST when the user names (or is looking for) a Xam* control — before writing any XAML, selecting NuGet packages, or searching documentation. Namespace URIs must be exact; wrong values cause immediate compile errors.

        Returns one entry per control: name, xmlns URI, prefix, NuGet package, and description. When that would pass ~25K characters (no filter, or a broad one), each control gets one line instead — name, markers and the first sentence of its description — and filtering by its name returns the full entry. Helper classes (command sources, base classes, automation peers, parts such as gauge ranges) are not controls: they are named in one line at the end, and get_wpf_api_reference opens each; one gets a full entry when the filter is its exact name or matches no control. Retired controls say which control Infragistics recommends instead. The exact `component` name returned is the key that chains into every other tool — reuse it verbatim:
          • get_wpf_api_reference(component) — full member list
          • search_wpf_docs(query, control: component) — how-to topics scoped to this control
          • get_wpf_project_scaffold(components: [component, ...]) — project setup
          • setup_wpf_theme(component) — named themes and style/resource files for this control

        Entries that ship named themes (legacy embedded-BAML `Theme="..."` styles or newer ThemeManager themes) are flagged inline with "🎨 Ships with named themes" and the exact `setup_wpf_theme(component: "...")` call to make (a one-line entry shows just 🎨) — check that marker before assuming a control needs hand-written Style/ControlTemplate overrides for dark mode, brand colors, or any other visual change.

        ⚠️ The API reference alone often isn't enough to write correct XAML or give correct advice — required child-element nesting is only one example. Documentation also covers data binding, editing/validation, filtering/sorting/grouping/summaries, exporting, performance, and known issues/breaking changes. Before writing non-trivial XAML or advising on configuration for a control, call search_wpf_docs(query, control: component) for a relevant topic, then get_wpf_doc on the result — except for styling/theming specifically, where setup_wpf_theme (see marker above) is the authoritative source, not search_wpf_docs. Skipping this is a common cause of structural errors, incorrect property usage, and outdated advice.
        """;

    public const string GetWpfApiReference = """
        Get full API documentation for an Infragistics WPF type: xmlns declaration, NuGet package, type summary, and all members (constructors, properties, methods, events) with descriptions. Methods, constructors and indexers come with their C# signature, one line per overload (e.g. `void Export(OutputFormat outputFormat, string fileName)`).

        Use after list_wpf_components (or search_wpf_api, if the exact type name isn't known yet) to resolve the component name. Also use to check whether a specific property or event exists on a known type — it returns the complete member list, including members inherited from Infragistics base classes (grouped under "inherited from `Base`" headings).

        Some names belong to several types in different namespaces and packages (e.g. SelectionType: XamDataGrid's and XamGrid's; XamComboEditor: the newer Infragistics.Controls.Editors one and the legacy Infragistics.Windows.Editors one). The name alone returns the type of the control family Infragistics recommends — never a retired control's (XamGrid, retired for XamDataGrid; the xamInputs such as XamMaskedInput, retiring for the xamEditors such as XamMaskedEditor), and a newer Infragistics.Controls / Infragistics.Themes copy before the legacy Infragistics.Windows one (XamComboEditor, ThemeManager); otherwise the most fully documented one — with an "is ambiguous" note listing the others and the call that opens each — by full name, e.g. get_wpf_api_reference("Infragistics.Windows.Editors.XamComboEditor"). Check its xmlns and NuGet package against the project before using the members.

        The xmlns line is resolved from the type's own assembly, so use it exactly as given — it can differ between types of one control (e.g. igDP for XamDataGrid, igThemes for DataPresenterRoyalDark, igPrim for primitives, or a clr-namespace: line). Static resource keys and commands (e.g. DockManagerBrushKeys.*, DataPresenterCommands.*) are listed with the properties, marked "(static field)" — use them via {x:Static prefix:Type.Member}. Protected properties and events are marked "(protected)", and a protected method's signature says "protected". Only a subclass can use them, so in a list of names they come after "protected:" (a method name when all its listed overloads are protected). An enum lists its values in declaration order with their numbers, and a [Flags] enum says how values combine. Nested classes show a "XAML name" (Outer+Inner). Members marked [Obsolete] are left out of the lists; looking one up with member returns an "⚠ OBSOLETE" line with Infragistics' note on what replaces it.

        Large types (mostly charts and grids, whose members are largely inherited) are compacted to stay under ~25K characters, giving up detail in this order until the response fits: events and methods are listed by name only first (properties keep full detail; an overloaded method once, with its overload count), then inherited members, and as a last resort all members; protected properties and events go to names before each of these steps. The response then says so in an "ℹ️ Compacted" line. Every member name is always listed. For full properties only, kind: "properties" is often small enough to come back uncompacted. To get full details (type, enum values, summary; for methods every overload's signature and parameter descriptions) for specific members, pass member: a case-insensitive name substring, combinable with kind — e.g. get_wpf_api_reference("XamCategoryChart", member: "YAxis") returns every YAxis* member, inherited ones included. When you already know which members you need, pass member up front.

        If a type's own member list is unexpectedly sparse, the response names its base type — call get_wpf_api_reference again on that base type to see the rest of the inherited surface.

        When a type has Brush-typed properties (e.g. Foreground, Background, Stroke) AND ships with named themes, the response ends with a computed "⚠️ ... ships with named themes" hint naming the exact setup_wpf_theme(component: "...") call to make — treat that as a hard stop before setting those properties directly. A named theme (Theme="..." or ThemeManager) may already cover the visual change more consistently than a one-off property override, and setup_wpf_theme/get_wpf_theme_resource/get_wpf_theme_palette read the real theme files, not a guess.

        ⚠️ Property names here are authoritative, but this tool only lists members — it does not show how properties combine in real XAML, which child elements a container accepts, or how to approach data binding, editing, performance, or other non-visual usage concerns. Never guess a property name from what sounds plausible — look it up here first. Before writing non-trivial XAML or giving configuration/usage advice, pass the same component name to search_wpf_docs(query, control: component) to find a relevant topic then get_wpf_doc(slug) to read the full working example — for styling/theming specifically, prefer the hint above (or call setup_wpf_theme directly) over search_wpf_docs, which has little to no theming coverage for many newer-family controls.
        """;

    public const string GetWpfProjectScaffold = """
        Generate dotnet CLI setup commands and XAML xmlns declarations for a new Infragistics WPF project.

        Call this when a user wants to start a new WPF project. Pass component names resolved via list_wpf_components. Returns:
          • dotnet new, dotnet add package, and dotnet restore commands
          • xmlns declarations for MainWindow.xaml

        This only scaffolds the project shell — it does not tell you how to configure each control. Once the project exists, follow the normal chain per component (get_wpf_api_reference, then search_wpf_docs(control: component) + get_wpf_doc) before writing real XAML for it.
        """;

    public const string SearchWpfApi = """
        Search Infragistics WPF API entries by keyword across type names, summaries, and member names. Multi-word queries use ranked OR matching — a type matching more words ranks higher, but matching just one word still returns it, so a natural-language phrase won't come back empty.

        Use when you don't know the exact type name or want to discover types related to a feature — e.g. the user describes a capability ("filter", "export", "pivot") rather than naming a control. Do NOT use to verify members on a known type — call get_wpf_api_reference instead, which returns the complete member list.

        Returns a ranked list of matching types (name, summary, NuGet package). The `typeName` of any result is the key that chains forward — reuse it verbatim in get_wpf_api_reference(component) for full members, or in search_wpf_docs(query, control: typeName) for how-to topics. When several types share a name, the result says so and gives the get_wpf_api_reference call with the full name that opens that one.
        """;

    public const string SearchWpfDocs = """
        Search Infragistics WPF how-to and conceptual documentation (2,300+ topics from the official docs-wpf and docs-common repositories, WPF content only) by keyword and/or control name — this is the FULL documentation set, covering far more than child-element nesting: getting started, layouts, styling/theming, data binding, editing/validation, filtering/sorting/grouping/summaries, exporting, performance, commands, persistence, known issues, and breaking changes.

        Use this whenever a task goes beyond "what members exist on this type" — i.e. whenever you need to know HOW to accomplish something with a control (any non-trivial XAML, behavior, styling, or configuration), not only when the control nests child content. Pass the exact component name already resolved via list_wpf_components / search_wpf_api / get_wpf_api_reference as `control` to scope results to that component instead of searching all 2,300+ topics blind.

        `query` uses ranked OR matching — a topic matching more words ranks higher, but matching just one word still returns it, so prefer 2-4 specific words over a full sentence (a full sentence still works, it's just less precise). `query` is optional: pass `control` alone to browse every topic for that component.

        Returns a ranked list of matching topics with slug, title, controls, tags, and a short summary — NOT the full content. This is a lookup step, not the final answer: always follow up with get_wpf_doc(slug) on the most relevant result(s) before writing any code or giving usage advice.

        For APPLYING or RE-COLORING a named theme, do not rely on these docs — use setup_wpf_theme (which mechanism applies + the exact ready-to-paste apply steps) and get_wpf_theme_palette (the theme's colors plus verified recolor steps) instead; those tools are authoritative for theming, the docs here only cover conceptual/how-to background.
        """;

    public const string GetWpfDoc = """
        Retrieve the full text and extracted XAML code examples for one WPF documentation topic — any topic type: getting started, layouts/nesting, styling/theming, data binding, editing/validation, filtering/sorting/grouping/summaries, exporting, performance, commands, persistence, known issues, breaking changes, etc. Not limited to structural/nesting topics.

        Use the exact slug returned by search_wpf_docs — this is always the last step of the discovery chain (list_wpf_components/search_wpf_api → get_wpf_api_reference → search_wpf_docs → get_wpf_doc), never the first call in a session. Returns the topic title, associated control names, tags, and the whole topic as Markdown with its code samples (XAML, C#, VB — verified working examples from Infragistics' official docs) in ``` fences. Topics longer than ~24K characters come in pages split at their section headings: the response lists each page's sections; pass page: 2, 3, … for the rest.

        Call this before writing XAML or giving configuration/usage advice for any control whose behavior isn't already confirmed by an existing working example — this is the most effective way to avoid build errors from guessed property names, runtime errors from invalid nesting, and incorrect advice on styling, data binding, performance, or any other topic covered by the docs.
        """;

    public const string SetupWpfTheme = """
        List available Infragistics WPF named themes and the raw XAML style/resource-dictionary files backing them, sourced directly from the official Infragistics/wpf-resources repository. Covers BOTH theming mechanisms used across the product — always check which ones apply to a control before writing code:

          1. Legacy "Infragistics.Windows.*" family (XamDataGrid/XamDataPresenter, XamRibbon, XamDockManager, XamTabControl, etc.) — named themes (MetroDark, RoyalDark, Office2013, ...) ship embedded as BAML **inside the component's own assembly**. Apply to one control by setting `Theme="MetroDark"` on it — no package or merge needed. The matching files under `DefaultStyles/{Folder}/` are for *customizing*: copy the relevant Style/ControlTemplate and override just what you need.
          2. ThemeManager themes — the newer "Infragistics.Controls.*" controls (charts, gauges, ...) AND most legacy ones too (XamDataGrid, the xamEditors, XamDockManager, XamRibbon, XamTabControl, ...), so for an app-wide theme this one line covers both families; a legacy control it covers is listed under both, with a note saying so. Themes are NOT embedded; apply via a separate `Infragistics.WPF.Themes.<Name>.Trial` NuGet package plus `Infragistics.Themes.ThemeManager.ApplicationTheme = new <Name>Theme();` in App.xaml.cs (the IG theme's class is `IgTheme`; do NOT manually merge the `Themes/{ThemeName}/` files into Application.Resources — that throws a runtime XamlParseException). The matching files under `Themes/{ThemeName}/` are for inspecting/customizing the exact brushes and templates that theme applies.

        Call this FIRST for any styling/theming task — before writing XAML, before advising which mechanism applies, and before calling get_wpf_theme_resource. For newer-family themes it also returns the COMPLETE ready-to-paste apply block (the `dotnet add package Infragistics.WPF.Themes.<Name>.Trial` line plus the `App.xaml.cs` ThemeManager call), so applying a real theme is fewer steps than hand-authoring brushes — always prefer it over inventing your own color scheme. Pass `component` and/or `theme` to filter; omit both to see the full list of theme names and legacy style folders. Returns exact `path` values — reuse them verbatim in get_wpf_theme_resource(path) to read the actual XAML content.
        """;

    public const string GetWpfThemeResource = """
        Retrieve the full raw XAML content of one theme/style resource-dictionary file from the official Infragistics/wpf-resources repository — real Style/ControlTemplate/brush definitions, not summarized.

        Use the exact `path` returned by setup_wpf_theme (e.g. "Themes/MetroDark/MetroDark.xamDataChart.xaml" or "DefaultStyles/Ribbon/RibbonMetroDark.xaml") — never guess this path. This is always the second step after setup_wpf_theme, never the first call.

        Use this when the user wants to customize/override part of a control's themed appearance (copy the real Style/ControlTemplate as a starting point instead of guessing property names or template structure), or wants to see exactly what a named theme changes for a given control.

        Nothing is cut off. Files up to ~24K characters come back whole. Larger ones (about half of them, up to ~660K) first return a contents overview: how many pages there are and which entries (x:Key or TargetType) start on each. Then either:
          • find: "<part of an x:Key, TargetType or element name>" — just the matching Style/ControlTemplate/brush entries, each in full, wrapped in the file's own root element so its xmlns declarations come along (e.g. find: "CheckBox"). The fastest way to the one style you need. An entry may be BasedOn or reference resources in a file its MergedDictionaries list (e.g. <Theme>.Styles.xaml) — get those the same way.
          • page: 1, 2, … — the file in order. Pages split between top-level elements (one bigger than a page continues on the next), and concatenated they are the exact file, e.g. for copying a whole theme file.
        """;

    public const string GetWpfThemePalette = """
        Return the color/brush PALETTE of one newer-family (ThemeManager) Infragistics WPF theme — the exact `<Color>` and `<SolidColorBrush>` resource keys, current values, and semantic groupings parsed from that theme's official `<Theme>.Theme.Colors.xaml` — plus the VERIFIED steps to recolor that theme (brand colors, a different accent) without creating a brand-new theme.

        Returns: the real keys (e.g. `Color_024` accent, `Color_028` error, base grays `Color_000`-`Color_009`, chart-series colors, plus the 5 primary `Brush01`-`Brush05`), grouped using the file's own section labels (never guessed), to read as a map of which color plays which role; then recolor steps for that theme. ⚠️ Overriding these palette keys does NOT recolor the theme (every theme file merges its own private copy of the palette, and ThemeManager adds its dictionary after the app's), and an override ResourceDictionary merged in App.xaml never wins. What works, verified in test apps on charts, grids, gauges, DockManager and standard WPF controls: control-level overrides (chart `Brushes`, grid Styles `BasedOn` the theme's compiled grid styles, DockManager brush keys, gauge `RangeBrushes`, copied templates for standard controls), or an extended theme — a subclass of the theme class that remaps theme files to copied, recolored ones. The steps name the exact class and file names for the requested theme.

        Only newer-family themes have a palette (MetroDark, RoyalDark, RoyalLight, Office2013, Office2010Blue, Metro, IG). Pass `theme` (case-insensitive; substring accepted) and optionally `filter` to narrow to a group/key/value (e.g. "accent", "chart", "Brush01", "00AADE"). If the user does NOT name a theme, detect the one the app already uses from the workspace FIRST — App.xaml.cs `ThemeManager.ApplicationTheme = new <Name>Theme();` (the IG theme's class is `IgTheme`), an `Infragistics.WPF.Themes.<Name>.Trial` PackageReference, or a `Theme="<Name>"` attribute — and if you cannot, call this tool with NO `theme` to get the chooser (palette-capable theme names + detection steps) and ask the user for a dark vs light base. When the user gives concrete colors (e.g. "neon purple"), YOU translate them to hex — the tool supplies the grounded palette and steps, it does not do color mapping. Prefer this over get_wpf_theme_resource when the user's goal is "change the colors of theme X" rather than reading one control's full template. This is a read-only introspection tool — it does not modify the user's project.
        """;
}
