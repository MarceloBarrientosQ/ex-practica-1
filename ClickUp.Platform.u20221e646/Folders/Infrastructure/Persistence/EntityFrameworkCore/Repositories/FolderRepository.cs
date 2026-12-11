using ClickUp.Platform.u20221e646.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Folders.Domain.Repositories;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ClickUp.Platform.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace ClickUp.Platform.u20221e646.Folders.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class FolderRepository(AppDbContext context) : BaseRepository<Folder>(context), IFolderRepository;