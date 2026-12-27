using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Ac.Remix;

namespace Ac.Distribution
{
    [DataContract]
    internal sealed class Item
    {
        [DataMember(Name="path",IsRequired=true)] public string Path {get;set;}
        [DataMember(Name="sha256",IsRequired=true)] public string Hash {get;set;}
    }

    [DataContract]
    internal sealed class Release
    {
        [DataMember(Name="format",IsRequired=true)] public int Format {get;set;}
        [DataMember(Name="version",IsRequired=true)] public string Number {get;set;}
        [DataMember(Name="commit",IsRequired=true)] public string Commit {get;set;}
        [DataMember(Name="size",IsRequired=true)] public long Size {get;set;}
        [DataMember(Name="sha256",IsRequired=true)] public string Hash {get;set;}
        [DataMember(Name="notes",IsRequired=true)] public string Notes {get;set;}
        [DataMember(Name="files",IsRequired=true)] public Item[] Files {get;set;}
        public string Identity {get;private set;}
        public bool IsNewer => new Version(Number)>new Version(Edition.Version);
        public string Asset => Edition.Repository+"/releases/download/v"+Number+"/"+Edition.Installer;
        public const int MaximumManifest=1024*1024;
        public const string Game="游戏文件", Guide="游戏说明";
        public static readonly string Exe=Edition.Title+".exe";
        static readonly Regex Digest=new Regex(@"\A[a-f0-9]{64}\z",RegexOptions.CultureInvariant);
        static readonly Regex Semver=new Regex(@"\A(0|[1-9]\d{0,4})\.(0|[1-9]\d{0,4})\.(0|[1-9]\d{0,4})\z",
                                                RegexOptions.CultureInvariant);

        public static string Sha(Stream input)
        {
            using(var sha=SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(input)).Replace("-","").ToLowerInvariant();
        }
        public static string FileSha(string path)
        {
            using(var input=File.OpenRead(path)) return Sha(input);
        }
        public static string PublicKey()
        {
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("release.pub"))
            using(var reader=new StreamReader(stream)) return reader.ReadToEnd().Trim();
        }

        // The first line is a base64 RSA PKCS#1 v1.5 signature over every
        // remaining byte. Verify the original UTF-8 bytes before parsing JSON.
        public static Release Read(byte[] envelope,string key)
        {
            if(envelope.Length<514 || envelope.Length>MaximumManifest || envelope[512]!=10)
                throw new InvalidDataException("manifest length");
            var sig=Convert.FromBase64String(Encoding.ASCII.GetString(envelope,0,512));
            using(var rsa=new RSACryptoServiceProvider(new CspParameters(24) {
                Flags=CspProviderFlags.CreateEphemeralKey
            })) {
                rsa.FromXmlString(key);
                if(rsa.KeySize!=3072 || !rsa.VerifyData(envelope,513,envelope.Length-513,
                    sig,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1))
                    throw new CryptographicException("manifest signature");
            }
            using(var bytes=new MemoryStream(envelope,513,envelope.Length-513,false)) {
                var data=(Release)new DataContractJsonSerializer(typeof(Release)).ReadObject(bytes);
                data.Validate();
                bytes.Position=0;
                data.Identity=Sha(bytes);
                return data;
            }
        }
        void Validate()
        {
            if(Format!=1 || !Semver.IsMatch(Number??"") || new Version(Number).ToString()!=Number ||
                !Regex.IsMatch(Commit??"",@"\A[0-9a-f]{40}\z") || !Digest.IsMatch(Hash??"") ||
                Size<1 || Size>2147483648L || string.IsNullOrWhiteSpace(Notes) || Notes.Length>520 ||
                Notes.Split('\n').Length>7 || Files==null || Files.Length>5000)
                throw new InvalidDataException("manifest fields");
            var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var item in Files) {
                if(item==null || !Digest.IsMatch(item.Hash??"") || !SafeName(item.Path) || !seen.Add(item.Path))
                    throw new InvalidDataException("manifest path");
            }
            foreach(var name in new[]{Exe,"ac_server.exe","ac_update.exe","version.json","online.cfg",
                                    Edition.Title+"_Data/Managed/Ac.Boot.dll"})
                if(!seen.Contains(Game+"/"+name)) throw new InvalidDataException("missing player");
            if(!seen.Contains(Guide+"/操作与联机说明.txt")) throw new InvalidDataException("missing guide");
        }
        static bool SafeName(string path)
        {
            if(string.IsNullOrEmpty(path) || path.Length>220 || path.Contains("\\") ||
                !(path.StartsWith(Game+"/",StringComparison.Ordinal) || path.StartsWith(Guide+"/",StringComparison.Ordinal)) ||
                path.StartsWith(Game+"/维护/",StringComparison.Ordinal) ||
                path.EndsWith(".lnk",StringComparison.OrdinalIgnoreCase)) return false;
            foreach(string part in path.Split('/'))
                if(part.Length==0 || part.Trim()!=part || part.EndsWith(".",StringComparison.Ordinal) ||
                    part.IndexOfAny(Path.GetInvalidFileNameChars())>=0 ||
                    Regex.IsMatch(part,@"^(con|aux|prn|nul|com\d|lpt\d)(\.|$)",RegexOptions.IgnoreCase)) return false;
            return true;
        }
        public void VerifyInstaller(Stream input)
        {
            input.Position=0;
            if(input.Length!=Size || Sha(input)!=Hash) throw new InvalidDataException("installer digest");
        }
        public void VerifyFiles(string root)
        {
            foreach(var file in Files)
                if(FileSha(Path.Combine(root,file.Path))!=file.Hash) throw new InvalidDataException("installed file");
        }
    }
}
