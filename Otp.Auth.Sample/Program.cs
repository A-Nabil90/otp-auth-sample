using OtpNet;
using QRCoder;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// One secret key per user/client [Encrypted at REST]
// Persist the key so it survives app restarts; otherwise a fresh key
// would invalidate any code already registered in the authenticator app.
const string secretKeyPath = "secret.key";
byte[] secretKey = File.Exists(secretKeyPath)
    ? File.ReadAllBytes(secretKeyPath)
    : GenerateAndPersistKey(secretKeyPath);
string base32SecretKey = Base32Encoding.ToString(secretKey);

static byte[] GenerateAndPersistKey(string path)
{
    byte[] key = KeyGeneration.GenerateRandomKey();
    File.WriteAllBytes(path, key);
    return key;
}

const string issuer = "OtpAuthSample";
const string user = "user@example.com";

app.MapGet("otp/qrcode", () =>
{
    string escapedUser = Uri.EscapeDataString(user);
    string escapedIssuer = Uri.EscapeDataString(issuer);

    string otpUri =
        $"otpauth://totp/{escapedIssuer}:{escapedUser}?secret={base32SecretKey}&issuer={escapedIssuer}&digits=6&period=30";

    using var qrGenerator = new QRCodeGenerator();
    using var qrCodeData = qrGenerator.CreateQrCode(otpUri, QRCodeGenerator.ECCLevel.Q);
    using var qrCode = new PngByteQRCode(qrCodeData);
    byte[] qrCodeImage = qrCode.GetGraphic(10);

    return Results.File(qrCodeImage, "image/png");
});

app.MapPost("otp/validate", (ValidateOtpRequest request) =>
{
    Totp totp = new(secretKey);
    bool isValid = totp.VerifyTotp(request.Code, out var timeStepMatched, VerificationWindow.RfcSpecifiedNetworkDelay);

    return Results.Ok(new { isValid });
});

app.Run();

internal record ValidateOtpRequest(string Code);