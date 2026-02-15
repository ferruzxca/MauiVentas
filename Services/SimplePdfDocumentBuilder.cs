using System.Text;

namespace AppGestorTecnologia.Services;

public static class SimplePdfDocumentBuilder
{
	public static byte[] BuildSinglePageTicket(IReadOnlyList<string> lines)
	{
		var contentBuilder = new StringBuilder();
		contentBuilder.AppendLine("BT");
		contentBuilder.AppendLine("/F1 12 Tf");
		contentBuilder.AppendLine("50 790 Td");

		for (var i = 0; i < lines.Count; i++)
		{
			if (i > 0)
			{
				contentBuilder.AppendLine("0 -18 Td");
			}

			contentBuilder.Append('(')
				.Append(EscapePdfText(lines[i]))
				.AppendLine(") Tj");
		}

		contentBuilder.AppendLine("ET");

		var contentStream = contentBuilder.ToString();
		var contentLength = Encoding.ASCII.GetByteCount(contentStream);

		var objects = new[]
		{
			"<< /Type /Catalog /Pages 2 0 R >>",
			"<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
			"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 5 0 R >> >> /Contents 4 0 R >>",
			$"<< /Length {contentLength} >>\nstream\n{contentStream}endstream",
			"<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>"
		};

		var pdf = new StringBuilder();
		pdf.AppendLine("%PDF-1.4");

		var offsets = new List<int>();
		for (var i = 0; i < objects.Length; i++)
		{
			offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
			pdf.Append(i + 1).AppendLine(" 0 obj");
			pdf.AppendLine(objects[i]);
			pdf.AppendLine("endobj");
		}

		var xrefOffset = Encoding.ASCII.GetByteCount(pdf.ToString());
		pdf.AppendLine("xref");
		pdf.Append("0 ").AppendLine((objects.Length + 1).ToString());
		pdf.AppendLine("0000000000 65535 f ");

		foreach (var offset in offsets)
		{
			pdf.Append(offset.ToString("D10"))
				.AppendLine(" 00000 n ");
		}

		pdf.AppendLine("trailer");
		pdf.AppendLine("<< /Size 6 /Root 1 0 R >>");
		pdf.AppendLine("startxref");
		pdf.AppendLine(xrefOffset.ToString());
		pdf.AppendLine("%%EOF");

		return Encoding.ASCII.GetBytes(pdf.ToString());
	}

	private static string EscapePdfText(string value) =>
		value
			.Replace("\\", "\\\\", StringComparison.Ordinal)
			.Replace("(", "\\(", StringComparison.Ordinal)
			.Replace(")", "\\)", StringComparison.Ordinal);
}
