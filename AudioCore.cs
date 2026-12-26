using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EAS
{
    public enum EDataFlow
    {
        eRender = 0,
        eCapture = 1,
        eAll = 2
    }

    public enum ERole
    {
        eConsole = 0,
        eMultimedia = 1,
        eCommunications = 2
    }

    public sealed class AudioDeviceInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public bool IsDefault { get; set; }
    }

    public sealed class SwitchResult
    {
        public bool Success { get; set; }
        public string NewDeviceName { get; set; }
        public int DeviceCount { get; set; }
        public string ErrorMessage { get; set; }
    }

    [ComImport]
    [Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    internal class MMDeviceEnumerator
    {
    }

    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMDeviceEnumerator
    {
        [PreserveSig]
        int EnumAudioEndpoints(EDataFlow dataFlow, uint dwStateMask, out IMMDeviceCollection ppDevices);

        [PreserveSig]
        int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice ppEndpoint);

        [PreserveSig]
        int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string pwstrId, out IMMDevice ppDevice);

        [PreserveSig]
        int RegisterEndpointNotificationCallback(IntPtr pClient);

        [PreserveSig]
        int UnregisterEndpointNotificationCallback(IntPtr pClient);
    }

    [Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMDeviceCollection
    {
        [PreserveSig]
        int GetCount(out uint pcDevices);

        [PreserveSig]
        int Item(uint nDevice, out IMMDevice ppDevice);
    }

    [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMDevice
    {
        [PreserveSig]
        int Activate(ref Guid iid, uint dwClsCtx, IntPtr pActivationParams, out IntPtr ppInterface);

        [PreserveSig]
        int OpenPropertyStore(uint stgmAccess, out IPropertyStore ppProperties);

        [PreserveSig]
        int GetId([MarshalAs(UnmanagedType.LPWStr)] out string ppstrId);

        [PreserveSig]
        int GetState(out uint pdwState);
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct PROPERTYKEY
    {
        public Guid fmtid;
        public uint pid;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct PROPVARIANT
    {
        public ushort vt;
        public ushort wReserved1;
        public ushort wReserved2;
        public ushort wReserved3;
        public IntPtr p;
        public int p2;
    }

    [Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IPropertyStore
    {
        [PreserveSig]
        int GetCount(out uint cProps);

        [PreserveSig]
        int GetAt(uint iProp, out PROPERTYKEY pkey);

        [PreserveSig]
        int GetValue(ref PROPERTYKEY key, out PROPVARIANT pv);

        [PreserveSig]
        int SetValue(ref PROPERTYKEY key, ref PROPVARIANT propvar);

        [PreserveSig]
        int Commit();
    }

    [ComImport]
    [Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")]
    internal class PolicyConfigClient
    {
    }

    [Guid("f8679f50-850a-41cf-9c72-430f290290c8")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IPolicyConfig
    {
        [PreserveSig]
        int GetMixFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr ppFormat);

        [PreserveSig]
        int GetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bDefault, IntPtr ppFormat);

        [PreserveSig]
        int ResetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName);

        [PreserveSig]
        int SetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr pEndpointFormat, IntPtr mixFormat);

        [PreserveSig]
        int GetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bDefault, IntPtr pmftDefaultPeriod, IntPtr pmftMinimumPeriod);

        [PreserveSig]
        int SetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr pmftPeriod);

        [PreserveSig]
        int GetShareMode([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr pMode);

        [PreserveSig]
        int SetShareMode([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, IntPtr mode);

        [PreserveSig]
        int GetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bFxStore, ref PROPERTYKEY key, out PROPVARIANT pv);

        [PreserveSig]
        int SetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bFxStore, ref PROPERTYKEY key, ref PROPVARIANT pv);

        [PreserveSig]
        int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, ERole role);

        [PreserveSig]
        int SetEndpointVisibility([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bVisible);
    }

    public static class AudioCore
    {
        private const uint DEVICE_STATE_ACTIVE = 0x00000001;
        private const uint STGM_READ = 0x00000000;
        private const ushort VT_LPWSTR = 31;

        [DllImport("ole32.dll")]
        private static extern int PropVariantClear(ref PROPVARIANT pvar);

        public static List<AudioDeviceInfo> GetActiveDevices(EDataFlow flow)
        {
            List<AudioDeviceInfo> result = new List<AudioDeviceInfo>();
            IMMDeviceEnumerator enumerator = null;
            IMMDeviceCollection collection = null;
            IMMDevice defaultDevice = null;

            try
            {
                enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
                int hr = enumerator.EnumAudioEndpoints(flow, DEVICE_STATE_ACTIVE, out collection);
                if (hr != 0 || collection == null)
                {
                    return result;
                }

                string defaultId = null;
                if (enumerator.GetDefaultAudioEndpoint(flow, ERole.eConsole, out defaultDevice) == 0 && defaultDevice != null)
                {
                    defaultDevice.GetId(out defaultId);
                }

                uint count;
                if (collection.GetCount(out count) != 0)
                {
                    return result;
                }

                for (uint i = 0; i < count; i++)
                {
                    IMMDevice device = null;
                    try
                    {
                        if (collection.Item(i, out device) == 0 && device != null)
                        {
                            string id;
                            if (device.GetId(out id) == 0 && !string.IsNullOrEmpty(id))
                            {
                                AudioDeviceInfo info = new AudioDeviceInfo();
                                info.Id = id;
                                info.Name = GetFriendlyName(device);
                                info.IsDefault = string.Equals(id, defaultId, StringComparison.OrdinalIgnoreCase);
                                result.Add(info);
                            }
                        }
                    }
                    finally
                    {
                        if (device != null) Marshal.ReleaseComObject(device);
                    }
                }

                result.Sort(delegate(AudioDeviceInfo a, AudioDeviceInfo b)
                {
                    return StringComparer.OrdinalIgnoreCase.Compare(a.Id, b.Id);
                });
            }
            catch
            {
            }
            finally
            {
                if (defaultDevice != null) Marshal.ReleaseComObject(defaultDevice);
                if (collection != null) Marshal.ReleaseComObject(collection);
                if (enumerator != null) Marshal.ReleaseComObject(enumerator);
            }

            return result;
        }

        public static SwitchResult CycleDevice(EDataFlow flow, bool includeCommunications)
        {
            SwitchResult res = new SwitchResult();
            try
            {
                List<AudioDeviceInfo> devices = GetActiveDevices(flow);
                res.DeviceCount = devices.Count;

                if (devices.Count == 0)
                {
                    res.Success = false;
                    res.ErrorMessage = flow == EDataFlow.eRender
                        ? Localization.Get("NoOutputsError")
                        : Localization.Get("NoInputsError");
                    return res;
                }

                if (devices.Count == 1)
                {
                    res.Success = true;
                    res.NewDeviceName = devices[0].Name;
                    return res;
                }

                int currentIndex = -1;
                for (int i = 0; i < devices.Count; i++)
                {
                    if (devices[i].IsDefault)
                    {
                        currentIndex = i;
                        break;
                    }
                }

                int nextIndex = (currentIndex + 1) % devices.Count;
                AudioDeviceInfo nextDevice = devices[nextIndex];

                SetDefaultDevice(nextDevice.Id, includeCommunications);

                res.Success = true;
                res.NewDeviceName = nextDevice.Name;
                return res;
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.ErrorMessage = ex.Message;
                return res;
            }
        }

        public static void SetDefaultDevice(string deviceId, bool includeCommunications)
        {
            IPolicyConfig policyConfig = null;
            try
            {
                policyConfig = (IPolicyConfig)new PolicyConfigClient();
                policyConfig.SetDefaultEndpoint(deviceId, ERole.eConsole);
                policyConfig.SetDefaultEndpoint(deviceId, ERole.eMultimedia);
                if (includeCommunications)
                {
                    policyConfig.SetDefaultEndpoint(deviceId, ERole.eCommunications);
                }
            }
            finally
            {
                if (policyConfig != null) Marshal.ReleaseComObject(policyConfig);
            }
        }

        private static string GetFriendlyName(IMMDevice device)
        {
            IPropertyStore store = null;
            try
            {
                if (device.OpenPropertyStore(STGM_READ, out store) != 0 || store == null)
                {
                    return Localization.Get("UnknownDevice");
                }

                PROPERTYKEY pkey;
                pkey.fmtid = new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0");
                pkey.pid = 14; // PKEY_Device_FriendlyName

                PROPVARIANT pv;
                if (store.GetValue(ref pkey, out pv) == 0)
                {
                    try
                    {
                        if (pv.vt == VT_LPWSTR && pv.p != IntPtr.Zero)
                        {
                            return Marshal.PtrToStringUni(pv.p);
                        }
                    }
                    finally
                    {
                        PropVariantClear(ref pv);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                if (store != null) Marshal.ReleaseComObject(store);
            }

            return Localization.Get("UnknownDevice");
        }
    }
}
