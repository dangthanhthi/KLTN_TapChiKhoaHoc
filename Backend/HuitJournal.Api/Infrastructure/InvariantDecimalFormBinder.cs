using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HuitJournal.Api.Infrastructure;

/// <summary>Multipart percentages follow the API's dot-decimal contract on every server locale.</summary>
public sealed class InvariantDecimalFormBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);
        if (value == ValueProviderResult.None || string.IsNullOrWhiteSpace(value.FirstValue))
        {
            if (Nullable.GetUnderlyingType(context.ModelType) != null) context.Result = ModelBindingResult.Success(null);
            else context.ModelState.AddModelError(context.ModelName, "Chưa nhập tỷ lệ tương đồng.");
            return Task.CompletedTask;
        }
        context.ModelState.SetModelValue(context.ModelName, value);
        if (decimal.TryParse(value.FirstValue, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal percent)) context.Result = ModelBindingResult.Success(percent);
        else context.ModelState.AddModelError(context.ModelName, "Tỷ lệ phải dùng dấu chấm thập phân và không có dấu phân nhóm.");
        return Task.CompletedTask;
    }
}
