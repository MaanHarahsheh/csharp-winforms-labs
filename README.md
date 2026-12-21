# C# Windows Forms Practice

Ten independent Windows Forms exercises by Maa'n Harahsheh cover drawing, geometry, structured records and text analysis. They use C#, Windows Forms and the .NET targets declared in each project.

## Project index

### Graphics

- [Bitmap Shape Animation](Graphics/bitmap-shape-animation) — Animate shapes on a bitmap.
- [Panel Shape Animation](Graphics/panel-shape-animation) — Animate shapes on a panel.

### Geometry

- [Coordinate Geometry Winforms](Geometry/coordinate-geometry-winforms) — Enter and format coordinate data.
- [Two-Point Line Calculator](Geometry/two-point-line-calculator) — Store multiple lines defined by their endpoints.

### Data management

- [Book and Chapter Editor](Data-Management/book-and-chapter-editor) — Enter books and associated chapter records.
- [Circle Record Sorter](Data-Management/circle-record-sorter) — Organize and sort circle records.
- [Health Center File Editor](Data-Management/health-center-projects/health-center-file-editor) — Read a delimited record into a grid.
- [Health Center Record Importer](Data-Management/health-center-projects/health-center-record-importer) — Explore a separate health-record import implementation.
- [Health Center Xml Import](Data-Management/health-center-projects/health-center-xml-import) — Read and write records in XML.

### Text processing

- [Text Statistics Winforms](Text-Processing/text-statistics-winforms) — Count uppercase letters and integer tokens.

## Open and run

Use Windows and Visual Studio with the **.NET desktop development** workload. Use a version that supports the selected SDK and solution format (including .slnx). Install the matching desktop SDK or Framework targeting pack.

| Windows target | Exercises |
|---|---|
| .NET Framework 4.7.2 | Coordinate geometry |
| .NET 8 | Panel shape animation, bitmap shape animation, book and chapter editor, health center XML import, text statistics |
| .NET 9 | Two-point line calculator, health center file editor |
| .NET 10 | Circle record sorter, health center record importer |

Open the solution in that exercise folder, select its form application and press Ctrl+F5. Use fictional records for file and XML input.

The chapter grid and the separate record importer’s XML branch are unfinished.

## Form layouts

[Bitmap animation form designer](Graphics/bitmap-shape-animation/WinFormsApp6/Form1.Designer.cs)

[Text statistics form designer](Text-Processing/text-statistics-winforms/WinFormsApp10/WinFormsApp10/Form1.Designer.cs)

## License

The [MIT License](LICENSE) covers the author's hand-written C# application code in `Graphics/`, `Geometry/`, `Data-Management/` and `Text-Processing/`. Generated designer files, settings, project templates and images are outside this grant. The grant applies to original code authored by Maa'n Harahsheh. Third-party libraries, images, artwork, audio and other externally supplied materials retain their own terms.
