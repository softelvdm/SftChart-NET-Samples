# SftChart/NET Samples

C# and VB.NET sample projects for **SftChart/NET 3.0**, a Windows Forms chart control for .NET 10 and the .NET Framework with the features of Microsoft's chart control (`System.Windows.Forms.DataVisualization`) and more, in an API of its own: 42 chart types, zooming, live data, annotations, export and printing, drawn with Direct2D.

![The SftChart/NET DemoSample](images/sftchart-net.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftChart%20NET%203%200?ProductId=3145)** · **[Documentation](https://softelvdm.com/Documentation/SftChart%20NET%203%200)** · **[Coming from MSChart](https://softelvdm.com/Documentation/SftChart%20NET%203%200/Topic/g_mschart)**

## What SftChart/NET does

- 42 chart types: line, spline, step, area, column, bar, point and bubble charts with their stacked variants, pie, doughnut, funnel and pyramid, ranges and timelines, stock, candlestick and other financial charts, radar and polar, error bar, box plot, waterfall, histogram, Pareto and heatmap, with 3D pies, doughnuts, columns and bars
- Any number of chart areas, axes, legends and titles; linear, logarithmic, date and category scales, scale breaks, strip lines, and date axes that leave out weekends, holidays and the hours outside a trading session
- Data binding to lists, `BindingSource`, `DataTable`, `DataView` and `DataSet`, arrays used without copies, live values appended with a limit, and financial formulas, statistics and trend lines
- Millions of values drawn in milliseconds, because lines, areas and steps are reduced to what each pixel column shows
- Zooming and scrolling with the mouse, the keyboard and scroll bars, a crosshair, cursors, tooltips, selection, and annotations the user can move, resize and edit
- PNG, JPEG, BMP, GIF, TIFF, EMF, SVG and PDF files, printing with a preview, the clipboard, and the whole chart saved as XML
- UI Automation for screen readers with every data point, a keyboard interface, a data table and a generated summary
- Dark mode that follows the application or the Windows setting (`DarkMode` set to `Application` or `Auto`), Windows High Contrast, Per-Monitor v2 DPI and right-to-left forms
- Property pages with a live preview in Visual Studio's designers for .NET 10 and the .NET Framework, and texts in English, French, German and Spanish
- .NET 10 (or later) and .NET Framework 4.7 (or later), Visual Studio 2019 or later
- Applications you build with SftChart/NET ship royalty-free

## Samples

| Sample | C# | VB.NET | Shows |
| --- | --- | --- | --- |
| DemoSample | [CSharp/DemoSample](CSharp/DemoSample) | [VB/DemoSample](VB/DemoSample) | Every chart type with data of its kind, with options for the palette, dark mode, high contrast, 3D, point labels, markers, the legend, tooltips, zooming, the crosshair and the animation, and buttons that show the print preview, save or copy the chart and show its data table |
| EventViewer | [CSharp/EventViewer](CSharp/EventViewer) | [VB/EventViewer](VB/EventViewer) | The events of a chart, from clicks, selection, zooming and the cursor to annotations and painting, with options that refuse hiding a series, keep a note inside the chart and set the tooltip texts, and a line drawn at the average in `PostPaint` |
| Monitor | [CSharp/Monitor](CSharp/Monitor) | [VB/Monitor](VB/Monitor) | Live values of three simulated sensors in a strip chart that keeps a history, with options for the window of time, the rate, the size of the history and announcements for screen readers, and a Pause button |

The documentation's [Samples](https://softelvdm.com/Documentation/SftChart%20NET%203%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftChart/NET from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftChart%20NET%203%200?ProductId=3145); the free trial works. Setup installs the control in `C:\Program Files (x86)\Softelvdm\SftChart NET 3.0\Bin`, where the sample projects look for it.
2. Open a sample's `.sln` file in Visual Studio and run it.

If the control is installed in another folder, set the `SftChartNETBin` environment variable to its `Bin` folder, or change the default in `Directory.Build.props`.

The samples are .NET Framework 4.8 projects. A .NET 10 project references the `Softelvdm.SftChartNET` NuGet package that Setup installs, as described in [Using SftChart/NET with .NET 10](https://softelvdm.com/Documentation/SftChart%20NET%203%200/Topic/g_dotnet10).

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftChart/NET documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftChart/NET itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
