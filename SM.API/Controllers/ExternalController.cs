using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.Application.Service.Storage;

namespace SM.API.Controllers;

public class ExternalController(
  IImageService imageService,
  IUrlResolver urlResolver
) : BaseController {
  private static readonly string[] AllowedExtensions = [
    ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"
  ];

  private static readonly string[] AllowedContentTypes = [
    "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp"
  ];

  [HttpPost("image")]
  [AllowAnonymous]
  public async Task<IActionResult> Upload([FromForm] ImageForm form, CancellationToken ct) {
    if (form.Image == null) {
      return AppResponse.BadRequest("Không có ảnh được upload");
    }

    var extension = Path.GetExtension(form.Image.FileName)?.ToLowerInvariant() ?? "";
    var contentType = form.Image.ContentType;

    if (!AllowedExtensions.Contains(extension) || !AllowedContentTypes.Contains(contentType)) {
      return AppResponse.BadRequest("Chỉ nhận file ảnh hợp lệ (jpg, png, gif, bmp, webp)");
    }

    await using var stream = form.Image.OpenReadStream();
    var url = await imageService.SaveAsync(stream, extension, ct);
    var imageUrl = urlResolver.Resolve(url);

    return AppResponse.Ok(imageUrl, "Lưu ảnh thành công");
  }
}

public class ImageForm {
  public IFormFile? Image { get; init; }
}