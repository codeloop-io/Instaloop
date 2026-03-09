using Supabase;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Imagekit.Sdk;

namespace instaloop
{
    internal class Globals
    {
        public static string AssetsPath = Path.Combine(Application.StartupPath, "assets");
        public static string LogopngPath = Path.Combine(AssetsPath, "logopng.png");
        public static string LogologinPath = Path.Combine(AssetsPath, "logologin.png");
        public static string downarrowPath = Path.Combine(AssetsPath, "downarrow.png");
        public static string ErrorImagePath = Path.Combine(AssetsPath, "error_image.png");
        public static string HomeImagePath = Path.Combine(AssetsPath, "home.png");
        public static string InHomeImagePath = Path.Combine(AssetsPath, "inhome.png");
        public static string SearchImagePath = Path.Combine(AssetsPath, "search.png");
        public static string LikeImagePath = Path.Combine(AssetsPath, "like.png");
        public static string InLikeImagePath = Path.Combine(AssetsPath, "inlike.png");
        public static string LikeredImagePath = Path.Combine(AssetsPath, "likered.png");
        public static string CommentImagePath = Path.Combine(AssetsPath, "comment.png");
        public static string DefaultProfilePicturePath = Path.Combine(AssetsPath, "defaultprofile.png");
        public static string AddImagePath = Path.Combine(AssetsPath, "add.png");
        public static string SendImagePath = Path.Combine(AssetsPath, "send.png");
        public static string CloseImagePath = Path.Combine(AssetsPath, "close.png");
        public static string UploadImagePath = Path.Combine(AssetsPath, "upload.png");
        public static string BackImagePath = Path.Combine(AssetsPath, "back.png");
        public static string ProgressImagePath = Path.Combine(AssetsPath, "progress.gif");
        public static string MessangerPath = Path.Combine(AssetsPath, "message.png");
        public static string backgroundPath = Path.Combine(AssetsPath, "background.jpg");
        public static string loadingPath = Path.Combine(AssetsPath, "loading.gif");
        public static string LogoicoPath = Path.Combine(AssetsPath, "logoico.ico");
        public static string FontPath = Path.Combine(AssetsPath, "font.ttf");

        public static string SupabaseUrl = "YOUR_SUPABASE_URL";
        public static string SupabaseKey = "YOUR_SUPABASE_KEY";
        public static Supabase.Client GetSupabaseClient()
        {
            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true
            };
            return new Supabase.Client(SupabaseUrl, SupabaseKey, options);
        }

        public static string ImageKitPublicKey = "YOUR_IMAGEKIT_PUBLIC_KEY";
        public static string ImageKitPrivateKey = "YOUR_IMAGEKIT_PRIVATE_KEY";
        public static string ImageKitUrlEndpoint = "YOUR_IMAGEKIT_URL";

        private static ImagekitClient _imageKitClient;
        public static ImagekitClient GetImageKitClient()
        {
            if (_imageKitClient == null)
            {
                _imageKitClient = new ImagekitClient(
                    publicKey: ImageKitPublicKey,
                    privateKey: ImageKitPrivateKey,
                    urlEndPoint: ImageKitUrlEndpoint
                );
            }
            return _imageKitClient;
        }
    }
}
