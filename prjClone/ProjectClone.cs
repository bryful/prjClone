using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Ude;
namespace prjClone
{
	public class ProjectClone
	{
		private string m_TargetDir = "";
		public string TargetDir
		{
			get { return m_TargetDir; }
			set
			{
				m_TargetDir = value;
				if (m_targetName == "")
				{
					m_targetName = Path.GetFileNameWithoutExtension(m_TargetDir);
				}
			}
		}
		private string m_NewDirName = "";
		public string NewDirName
		{
			get { return m_NewDirName; }
			set 
			{ 
				m_NewDirName = value; 
				if (m_newName == "")
				{
					m_newName = Path.GetFileNameWithoutExtension(m_NewDirName);
				}
			}
		}
		private List<CodeItem> m_TargetFiles = new List<CodeItem>();
		public ProjectClone()
		{
			m_TargetDir = string.Empty;
		}

		private string m_targetName = "";
		public string TargetName
		{
			get { return m_targetName; }
			set { m_targetName = value; }
		}
		private string m_newName = "";
		public string NewName
		{
			get { return m_newName; }
			set { m_newName = value; }
		}

		private bool IsMathDir(string dir)
		{
			if (string.IsNullOrEmpty(dir)) return false;
			string n = Path.GetFileName(dir);
			if ((n == "bin") || (n == "x64") || (n == "obj") || (n == "bin")) return false;
			return true;
		}
		private void ListupSub(string basePath, string dir)
		{
			if (Directory.Exists(dir) == false) return;
			string[] files = System.IO.Directory.GetFiles(dir);
			if (files.Length <= 0) return;
			foreach (string file in files)
			{
				CodeItem rlPath = new CodeItem(file, basePath);
				m_TargetFiles.Add(rlPath);
			}
			string[] dirs = System.IO.Directory.GetDirectories(dir);
			foreach (string sd in dirs)
			{
				if (IsMathDir(sd) == false) continue;
				ListupSub(basePath, sd);
			}
		}
		public bool ListupFiles(string path)
		{
			m_TargetFiles.Clear();
			if (Directory.Exists(path) == false) return false;
			ListupSub(path, path);
			bool ret = (m_TargetFiles.Count > 0);
			if (ret)
			{
				m_TargetDir = path;
			}
			return (m_TargetFiles.Count > 0);
		}
		public string TargetListToString()
		{
			StringBuilder sb = new StringBuilder();
			foreach (CodeItem f in m_TargetFiles)
			{
				sb.AppendLine(f.ToString());
			}
			return sb.ToString();
		}
		public ProjectClone(string path)
		{
			m_TargetDir = path;
			m_targetName = Path.GetFileNameWithoutExtension(path);
		}
		public ProjectClone(string path, string nn)
		{
			m_TargetDir = path;
			m_targetName = nn;
		}
		private bool DupFile(CodeItem ci)
		{
			bool ret = false;
			try
			{
				string src = Path.Combine(m_TargetDir, ci.FullName);

				string nn = ci.Name;
				if (nn.IndexOf(m_targetName)>=0)
				{
					nn = nn.Replace(m_targetName, m_newName);
				}
				nn = Path.Combine(ci.Dir, nn);
				string dstDir = Path.Combine(m_NewDirName, ci.Dir);
				if (Directory.Exists(dstDir) == false)
				{
					Directory.CreateDirectory(dstDir);
				}
				string dst = Path.Combine(m_NewDirName, nn);

				if (ci.isCode && (ci.encoder != null))
				{
					string content = File.ReadAllText(src, ci.encoder);
					Encoding targetEnc = ci.encoder;
					if (ci.encoder.WebName == "utf-8")
					{
						targetEnc = new UTF8Encoding(false); // BOMなし
					}
					string content2 = content.Replace(m_targetName, m_newName);
					Console.WriteLine($"Replace {src} to {dst}");
					File.WriteAllText(dst, content2, Encoding.UTF8);
				}
				else
				{
					Console.WriteLine($"Copying {src} to {dst}");
					File.Copy(src, dst, true);
				}
				ret = true;


			}
			catch(Exception ex)
			{
				Console.WriteLine($"Failed to duplicate file {ci.FullName}\r\n{ex.ToString()}");
				ret = false;
			}
			return ret;
		}
		public bool ExecuteClone()
		{
			bool ret = false;
			if (m_newName == "") return ret;
			if (ListupFiles(m_TargetDir) == false) return ret;

			string nd = Path.GetDirectoryName(m_NewDirName) ?? "";
			if (nd == "")
			{
				m_NewDirName = Path.Combine(Directory.GetCurrentDirectory(), m_newName);
			}
			foreach (CodeItem ci in m_TargetFiles)
			{
				if (DupFile(ci) == false)
				{
					return false;
				}
			}
			ret = true;
			return ret;
		}
	}

	public class CodeItem
	{
		public bool isCode  { get; set; } = false;
		public Encoding? encoder { get; set; } = null;
		public string Dir { get; set; } = "";
		public string Name { get; set; } = "";
		public string FullName { get { return Path.Combine(Dir, Name); } }
		public CodeItem(string p,string basePath="")
		{
			isCode = ChkIsCode(p);
			if (isCode)
			{
				encoder = DetectEncodingAdvanced(p);
			}
			string n = "";
			if ((p != "") && (p.IndexOf(basePath) == 0))
			{
				n = p.Substring(basePath.Length);
			}
			else
			{
				n = p;
			}
			Dir = Path.GetDirectoryName(n) ?? "";
			if ((Dir.Length > 0) && (Dir[0]=='\\'))
			{
				Dir = Dir.Substring(1);
			}
			Name = Path.GetFileName(n);
		}
		public new string ToString()
		{
			return $"Dir: {Dir},Name: {Name},FullName: {FullName}, IsCode: {isCode}, Encoding: {encoder?.WebName} ";
		}
		public static bool ChkIsCode(string p)
		{
			bool ret = false;
			string ext = System.IO.Path.GetExtension(p).ToLower();
			switch(ext)
			{
				case ".cs":
				case ".vb":
				case ".cpp":
				case ".c":
				case ".h":
				case ".r":
				case ".vcxproj":
				case ".filters":
				case ".csproj":
				case ".user":
				case ".slnx":
				case ".sln":
				case ".resx":
				case ".settings":
					ret = true;
					break;
				default:
					ret = false;
					break;
			}
			return ret;
		}
		public static Encoding DetectEncodingAdvanced(string filePath)
		{
			byte[] buffer = File.ReadAllBytes(filePath);

			// BOMチェック
			if (buffer.Length >= 3 && buffer[0] == 0xEF && buffer[1] == 0xBB && buffer[2] == 0xBF)
				return Encoding.UTF8;
			if (buffer.Length >= 2 && buffer[0] == 0xFF && buffer[1] == 0xFE)
				return Encoding.Unicode;

			// UTF-8として解釈を試みる
			try
			{
				Encoding utf8 = new UTF8Encoding(false, true); // throwOnInvalidBytes = true
				string test = utf8.GetString(buffer);
				// 成功すればUTF-8の可能性が高い
				if (!string.IsNullOrEmpty(test))
					return Encoding.UTF8;
			}
			catch (DecoderFallbackException)
			{
				// UTF-8として無効 → Shift-JISの可能性
			}

			// Udeで検出
			using (MemoryStream ms = new MemoryStream(buffer))
			{
				Ude.CharsetDetector detector = new Ude.CharsetDetector();
				detector.Feed(ms);
				detector.DataEnd();

				if (detector.Charset != null)
				{
					try
					{
						return Encoding.GetEncoding(detector.Charset);
					}
					catch
					{
						// エンコーディング名が無効な場合
					}
				}
			}

			// 日本語環境ではShift-JISを試す
			if (System.Globalization.CultureInfo.CurrentCulture.Name.StartsWith("ja"))
			{
				return Encoding.GetEncoding("shift_jis");
			}

			return Encoding.UTF8;
		}

	}
}
