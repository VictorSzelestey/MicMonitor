namespace MicMonitorToggle;

internal static class WindowsAudioListen
{
    private const uint StgmRead=0, StgmWrite=1, ClsctxAll=0x17; private const ushort VtBool=11;
    private static readonly PropertyKey ListenKey=new(new Guid("24dbb0fc-9311-4b3d-9cf0-18ff155639d4"),1);
    public static List<MicrophoneItem> ListMicrophones()
    {
        using var enumerator=new MMDeviceEnumerator();
        return enumerator.EnumerateAudioEndPoints(DataFlow.Capture,DeviceState.Active).Select(d=>new MicrophoneItem(d.ID,d.FriendlyName)).ToList();
    }
    public static bool? GetListenState(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        return ReadListenState(id);
    }
    public static void SetListenState(string id,bool enabled)
    {
        if(string.IsNullOrWhiteSpace(id)) throw new InvalidOperationException("No microphone is selected.");
        IMMDeviceEnumerator? enumerator=null; IMMDevice? device=null; IPropertyStore? store=null;
        try
        {
            var type=Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E"),true)!;
            enumerator=(IMMDeviceEnumerator)Activator.CreateInstance(type)!;
            Marshal.ThrowExceptionForHR(enumerator.GetDevice(id,out device));
            Marshal.ThrowExceptionForHR(device.OpenPropertyStore(StgmWrite,out store));
            PropertyKey key=ListenKey;
            PropVariant value=new(){VariantType=VtBool,BooleanValue=enabled?(short)-1:(short)0};
            Marshal.ThrowExceptionForHR(store.SetValue(ref key,ref value));
            Marshal.ThrowExceptionForHR(store.Commit());
        }
        finally { Release(store); Release(device); Release(enumerator); }
        if(GetListenState(id)!=enabled) throw new InvalidOperationException("Windows did not confirm the requested setting.");
    }
    private static bool? ReadListenState(string deviceId)
    {
        Match m=Regex.Match(deviceId,@"\{(?<id>[0-9a-fA-F-]{36})\}\s*$"); if(!m.Success)return null;
        string keyPath=$@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\Capture\{{{m.Groups["id"].Value}}}\Properties";
        using var root=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,RegistryView.Registry64);
        using var key=root.OpenSubKey(keyPath,false); object? value=key?.GetValue("{24dbb0fc-9311-4b3d-9cf0-18ff155639d4},1");
        if(value is byte[] data&&data.Length>=10&&BitConverter.ToUInt16(data,0)==VtBool)return BitConverter.ToInt16(data,8)!=0;
        if(value is int i)return i!=0;if(value is string s&&bool.TryParse(s,out bool result))return result;return null;
    }
    private static void Release(object? value){if(value is not null&&Marshal.IsComObject(value))Marshal.FinalReleaseComObject(value);}
    [DllImport("ole32.dll",PreserveSig=true)] private static extern int PropVariantClear(ref PropVariant value);
    [ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator { [PreserveSig]int EnumAudioEndpoints(EDataFlow f,uint m,out IMMDeviceCollection c); [PreserveSig]int GetDefaultAudioEndpoint(EDataFlow f,int r,out IMMDevice d); [PreserveSig]int GetDevice([MarshalAs(UnmanagedType.LPWStr)]string id,out IMMDevice d); [PreserveSig]int RegisterEndpointNotificationCallback(IntPtr c); [PreserveSig]int UnregisterEndpointNotificationCallback(IntPtr c); }
    [ComImport,Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] private interface IMMDeviceCollection{[PreserveSig]int GetCount(out uint c);[PreserveSig]int Item(uint i,out IMMDevice d);}
    [ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] private interface IMMDevice{[PreserveSig]int Activate(ref Guid iid,uint ctx,IntPtr p,out IntPtr o);[PreserveSig]int OpenPropertyStore(uint mode,out IPropertyStore p);[PreserveSig]int GetId([MarshalAs(UnmanagedType.LPWStr)]out string id);[PreserveSig]int GetState(out uint state);}
    [ComImport,Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] private interface IPropertyStore{[PreserveSig]int GetCount(out uint c);[PreserveSig]int GetAt(uint i,out PropertyKey k);[PreserveSig]int GetValue(ref PropertyKey k,out PropVariant v);[PreserveSig]int SetValue(ref PropertyKey k,ref PropVariant v);[PreserveSig]int Commit();}
    private enum EDataFlow{Render=0,Capture=1,All=2}
    [StructLayout(LayoutKind.Sequential)] private struct PropertyKey(Guid format,uint pid){public Guid FormatId=format;public uint PropertyId=pid;}
    [StructLayout(LayoutKind.Explicit)] private struct PropVariant{[FieldOffset(0)]public ushort VariantType;[FieldOffset(8)]public short BooleanValue;[FieldOffset(8)]public IntPtr PointerValue;}
}
