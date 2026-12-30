using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

internal static class CounterpartyCrudToolRequests
{
    internal static CreateCounterpartyRequest Create(
        string kind,
        string displayName,
        string? roles,
        string? verificationLevel,
        string? dataSource,
        string? visibilityMode,
        string? storefrontScopeIds,
        string? tags,
        string? description,
        string? parentCounterpartyId,
        string? legalName,
        string? taxId,
        string? registrationNumber,
        string? email,
        string? phone,
        string? addressJson,
        string? avatarAttachmentId,
        string? documentAttachmentIds,
        out string? error)
    {
        var request = new CreateCounterpartyRequest();
        PopulateCreateShared(
            request, kind, displayName, roles, verificationLevel, dataSource, visibilityMode, storefrontScopeIds, tags,
            description, parentCounterpartyId, legalName, taxId, registrationNumber, email, phone, addressJson,
            avatarAttachmentId, documentAttachmentIds, out error);
        return request;
    }

    internal static UpdateCounterpartyRequest Update(
        string id,
        string? displayName,
        string? roles,
        string? status,
        string? verificationLevel,
        string? visibilityMode,
        string? storefrontScopeIds,
        string? tags,
        string? description,
        string? parentCounterpartyId,
        string? legalName,
        string? taxId,
        string? registrationNumber,
        string? email,
        string? phone,
        string? addressJson,
        string? avatarAttachmentId,
        bool clearAvatarAttachment,
        string? documentAttachmentIds,
        out string? error)
    {
        var parsedDisplayName = CounterpartyToolInput.ParseLocalizedText(displayName, nameof(displayName), required: false, out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedDescription = CounterpartyToolInput.ParseLocalizedText(description, nameof(description), required: false, out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedAddress = CounterpartyToolInput.ParseAddress(addressJson, out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedRoles = CounterpartyToolInput.ParseEnumList<CounterpartyRole>(roles, nameof(roles), out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedStorefrontScope = CounterpartyToolInput.ParseGuidList(storefrontScopeIds, nameof(storefrontScopeIds), out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedTags = CounterpartyToolInput.ParseStringList(tags, nameof(tags), out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedDocumentAttachmentIds = CounterpartyToolInput.ParseGuidList(documentAttachmentIds, nameof(documentAttachmentIds), out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedStatus = CounterpartyToolInput.ParseOptionalEnum<CounterpartyStatus>(status, out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedVerificationLevel = CounterpartyToolInput.ParseOptionalEnum<VerificationLevel>(verificationLevel, out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var parsedVisibilityMode = CounterpartyToolInput.ParseOptionalEnum<VisibilityMode>(visibilityMode, out error);
        if (error is not null)
        {
            return new UpdateCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        }

        var request = new UpdateCounterpartyRequest
        {
            Id = CounterpartyToolInput.ToGuid(id),
            DisplayName = parsedDisplayName,
            LegalName = CounterpartyToolInput.OptionalString(legalName),
            TaxId = CounterpartyToolInput.OptionalString(taxId),
            RegistrationNumber = CounterpartyToolInput.OptionalString(registrationNumber),
            Status = parsedStatus,
            VerificationLevel = parsedVerificationLevel,
            VisibilityMode = parsedVisibilityMode,
            Description = parsedDescription,
            ParentCounterpartyId = CounterpartyToolInput.ToGuidOrNull(parentCounterpartyId),
            Email = CounterpartyToolInput.OptionalString(email),
            Phone = CounterpartyToolInput.OptionalString(phone),
            Address = parsedAddress,
            AvatarAttachmentId = CounterpartyToolInput.ToGuidOrNull(avatarAttachmentId),
            ClearAvatarAttachment = clearAvatarAttachment,
        };
        request.Roles.Add(parsedRoles);
        request.StorefrontScope.Add(parsedStorefrontScope);
        request.Tags.Add(parsedTags);
        request.DocumentAttachmentIds.Add(parsedDocumentAttachmentIds);
        return request;
    }

    internal static ImportCounterpartyRequest Import(
        string id,
        string kind,
        string displayName,
        string? roles,
        string? verificationLevel,
        string? dataSource,
        string? visibilityMode,
        string? storefrontScopeIds,
        string? tags,
        string? description,
        string? parentCounterpartyId,
        string? legalName,
        string? taxId,
        string? registrationNumber,
        string? email,
        string? phone,
        string? addressJson,
        string? avatarAttachmentId,
        string? documentAttachmentIds,
        out string? error)
    {
        var request = new ImportCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(id) };
        PopulateImportShared(
            request, kind, displayName, roles, verificationLevel, dataSource, visibilityMode, storefrontScopeIds, tags,
            description, parentCounterpartyId, legalName, taxId, registrationNumber, email, phone, addressJson,
            avatarAttachmentId, documentAttachmentIds, out error);
        return request;
    }

    private static void PopulateCreateShared(
        CreateCounterpartyRequest request,
        string kind,
        string displayName,
        string? roles,
        string? verificationLevel,
        string? dataSource,
        string? visibilityMode,
        string? storefrontScopeIds,
        string? tags,
        string? description,
        string? parentCounterpartyId,
        string? legalName,
        string? taxId,
        string? registrationNumber,
        string? email,
        string? phone,
        string? addressJson,
        string? avatarAttachmentId,
        string? documentAttachmentIds,
        out string? error)
    {
        if (!CounterpartyToolInput.TryParseEnum<CounterpartyKind>(kind, out var parsedKind))
        {
            error = "kind is invalid";
            return;
        }

        request.Kind = parsedKind;
        request.DisplayName = CounterpartyToolInput.ParseLocalizedText(displayName, nameof(displayName), required: true, out error);
        if (error is not null)
        {
            return;
        }

        request.LegalName = CounterpartyToolInput.OptionalString(legalName);
        request.TaxId = CounterpartyToolInput.OptionalString(taxId);
        request.RegistrationNumber = CounterpartyToolInput.OptionalString(registrationNumber);
        request.Email = CounterpartyToolInput.OptionalString(email);
        request.Phone = CounterpartyToolInput.OptionalString(phone);
        request.Description = CounterpartyToolInput.ParseLocalizedText(description, nameof(description), required: false, out error);
        if (error is not null)
        {
            return;
        }

        request.Address = CounterpartyToolInput.ParseAddress(addressJson, out error);
        if (error is not null)
        {
            return;
        }

        request.ParentCounterpartyId = CounterpartyToolInput.ToGuidOrNull(parentCounterpartyId);
        request.AvatarAttachmentId = CounterpartyToolInput.ToGuidOrNull(avatarAttachmentId);

        request.Roles.Add(CounterpartyToolInput.ParseEnumList<CounterpartyRole>(roles, nameof(roles), out error));
        if (error is not null)
        {
            return;
        }

        request.StorefrontScope.Add(CounterpartyToolInput.ParseGuidList(storefrontScopeIds, nameof(storefrontScopeIds), out error));
        if (error is not null)
        {
            return;
        }

        request.Tags.Add(CounterpartyToolInput.ParseStringList(tags, nameof(tags), out error));
        if (error is not null)
        {
            return;
        }

        request.DocumentAttachmentIds.Add(CounterpartyToolInput.ParseGuidList(documentAttachmentIds, nameof(documentAttachmentIds), out error));
        if (error is not null)
        {
            return;
        }

        request.VerificationLevel = CounterpartyToolInput.ParseOptionalEnum<VerificationLevel>(verificationLevel, out error);
        if (error is not null)
        {
            return;
        }

        request.DataSource = CounterpartyToolInput.ParseOptionalEnum<DataSource>(dataSource, out error);
        if (error is not null)
        {
            return;
        }

        request.VisibilityMode = CounterpartyToolInput.ParseOptionalEnum<VisibilityMode>(visibilityMode, out error);
    }

    private static void PopulateImportShared(
        ImportCounterpartyRequest request,
        string kind,
        string displayName,
        string? roles,
        string? verificationLevel,
        string? dataSource,
        string? visibilityMode,
        string? storefrontScopeIds,
        string? tags,
        string? description,
        string? parentCounterpartyId,
        string? legalName,
        string? taxId,
        string? registrationNumber,
        string? email,
        string? phone,
        string? addressJson,
        string? avatarAttachmentId,
        string? documentAttachmentIds,
        out string? error)
    {
        if (!CounterpartyToolInput.TryParseEnum<CounterpartyKind>(kind, out var parsedKind))
        {
            error = "kind is invalid";
            return;
        }

        request.Kind = parsedKind;
        request.DisplayName = CounterpartyToolInput.ParseLocalizedText(displayName, nameof(displayName), required: true, out error);
        if (error is not null)
        {
            return;
        }

        request.LegalName = CounterpartyToolInput.OptionalString(legalName);
        request.TaxId = CounterpartyToolInput.OptionalString(taxId);
        request.RegistrationNumber = CounterpartyToolInput.OptionalString(registrationNumber);
        request.Email = CounterpartyToolInput.OptionalString(email);
        request.Phone = CounterpartyToolInput.OptionalString(phone);
        request.Description = CounterpartyToolInput.ParseLocalizedText(description, nameof(description), required: false, out error);
        if (error is not null)
        {
            return;
        }

        request.Address = CounterpartyToolInput.ParseAddress(addressJson, out error);
        if (error is not null)
        {
            return;
        }

        request.ParentCounterpartyId = CounterpartyToolInput.ToGuidOrNull(parentCounterpartyId);
        request.AvatarAttachmentId = CounterpartyToolInput.ToGuidOrNull(avatarAttachmentId);

        request.Roles.Add(CounterpartyToolInput.ParseEnumList<CounterpartyRole>(roles, nameof(roles), out error));
        if (error is not null)
        {
            return;
        }

        request.StorefrontScope.Add(CounterpartyToolInput.ParseGuidList(storefrontScopeIds, nameof(storefrontScopeIds), out error));
        if (error is not null)
        {
            return;
        }

        request.Tags.Add(CounterpartyToolInput.ParseStringList(tags, nameof(tags), out error));
        if (error is not null)
        {
            return;
        }

        request.DocumentAttachmentIds.Add(CounterpartyToolInput.ParseGuidList(documentAttachmentIds, nameof(documentAttachmentIds), out error));
        if (error is not null)
        {
            return;
        }

        request.VerificationLevel = CounterpartyToolInput.ParseOptionalEnum<VerificationLevel>(verificationLevel, out error);
        if (error is not null)
        {
            return;
        }

        request.DataSource = CounterpartyToolInput.ParseOptionalEnum<DataSource>(dataSource, out error);
        if (error is not null)
        {
            return;
        }

        request.VisibilityMode = CounterpartyToolInput.ParseOptionalEnum<VisibilityMode>(visibilityMode, out error);
    }
}
