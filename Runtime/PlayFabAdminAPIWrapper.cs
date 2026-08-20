using System.Threading.Tasks;
using PlayFab;
using ThomasBrown.PlayFab;
#if ENABLE_PLAYFABADMIN_API
using PlayFab.AdminModels;
#endif

namespace BreakstepStudios.Scripts.Runtime.PlayFab
{
    public static class PlayFabAdminAPIWrapper
    {
#if ENABLE_PLAYFABADMIN_API
        /// <inheritdoc cref="PlayFabAdminAPI.GetTitleData"/>
        public static Task<PlayFabCommonResponse<GetTitleDataResult>> GetTitleDataAsync(GetTitleDataRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<GetTitleDataResult>>();
            PlayFabAdminAPI.GetTitleData(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<GetTitleDataResult>(result,null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<GetTitleDataResult>(null, error));
            });
            return taskCompletionSource.Task;
        }
        
        /// <inheritdoc cref="PlayFabAdminAPI.SetTitleData"/>
        public static Task<PlayFabCommonResponse<SetTitleDataResult>> SetTitleDataAsync(SetTitleDataRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<SetTitleDataResult>>();
            PlayFabAdminAPI.SetTitleData(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<SetTitleDataResult>(result,null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<SetTitleDataResult>(null, error));
            });
            return taskCompletionSource.Task;
        }
        
        /// <inheritdoc cref="PlayFabAdminAPI.GetCatalogItems"/>
        public static Task<PlayFabCommonResponse<GetCatalogItemsResult>> GetCatalogItemsAsync(GetCatalogItemsRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<GetCatalogItemsResult>>();
            PlayFabAdminAPI.GetCatalogItems(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<GetCatalogItemsResult>(result,null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<GetCatalogItemsResult>(null, error));
            });
            return taskCompletionSource.Task;
        }
        
        /// <inheritdoc cref="PlayFabAdminAPI.SetCatalogItems"/>
        public static Task<PlayFabCommonResponse<UpdateCatalogItemsResult>> SetCatalogItemsAsync(UpdateCatalogItemsRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<UpdateCatalogItemsResult>>();
            PlayFabAdminAPI.SetCatalogItems(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<UpdateCatalogItemsResult>(result,null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<UpdateCatalogItemsResult>(null, error));
            });
            return taskCompletionSource.Task;
        }
        
        /// <inheritdoc cref="PlayFabAdminAPI.UpdateCatalogItems"/>
        public static Task<PlayFabCommonResponse<UpdateCatalogItemsResult>> UpdateCatalogItemsAsync(UpdateCatalogItemsRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<UpdateCatalogItemsResult>>();
            PlayFabAdminAPI.UpdateCatalogItems(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<UpdateCatalogItemsResult>(result,null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<UpdateCatalogItemsResult>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.GetStoreItems"/>
        public static Task<PlayFabCommonResponse<GetStoreItemsResult>> GetStoreItemsAsync(GetStoreItemsRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<GetStoreItemsResult>>();
            PlayFabAdminAPI.GetStoreItems(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<GetStoreItemsResult>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<GetStoreItemsResult>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.SetStoreItems"/>
        public static Task<PlayFabCommonResponse<UpdateStoreItemsResult>> SetStoreItemsAsync(UpdateStoreItemsRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<UpdateStoreItemsResult>>();
            PlayFabAdminAPI.SetStoreItems(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<UpdateStoreItemsResult>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<UpdateStoreItemsResult>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.ListVirtualCurrencyTypes"/>
        public static Task<PlayFabCommonResponse<ListVirtualCurrencyTypesResult>> ListVirtualCurrencyTypesAsync(ListVirtualCurrencyTypesRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<ListVirtualCurrencyTypesResult>>();
            PlayFabAdminAPI.ListVirtualCurrencyTypes(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<ListVirtualCurrencyTypesResult>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<ListVirtualCurrencyTypesResult>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.AddVirtualCurrencyTypes"/>
        public static Task<PlayFabCommonResponse<BlankResult>> AddVirtualCurrencyTypesAsync(AddVirtualCurrencyTypesRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<BlankResult>>();
            PlayFabAdminAPI.AddVirtualCurrencyTypes(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<BlankResult>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<BlankResult>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.RemoveVirtualCurrencyTypes"/>
        public static Task<PlayFabCommonResponse<BlankResult>> RemoveVirtualCurrencyTypesAsync(RemoveVirtualCurrencyTypesRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<BlankResult>>();
            PlayFabAdminAPI.RemoveVirtualCurrencyTypes(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<BlankResult>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<BlankResult>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.GetTasks"/>
        public static Task<PlayFabCommonResponse<GetTasksResult>> GetTasksAsync(GetTasksRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<GetTasksResult>>();
            PlayFabAdminAPI.GetTasks(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<GetTasksResult>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<GetTasksResult>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.CreateCloudScriptTask"/>
        public static Task<PlayFabCommonResponse<CreateTaskResult>> CreateCloudScriptTaskAsync(CreateCloudScriptTaskRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<CreateTaskResult>>();
            PlayFabAdminAPI.CreateCloudScriptTask(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<CreateTaskResult>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<CreateTaskResult>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.UpdateTask"/>
        public static Task<PlayFabCommonResponse<EmptyResponse>> UpdateTaskAsync(UpdateTaskRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<EmptyResponse>>();
            PlayFabAdminAPI.UpdateTask(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<EmptyResponse>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<EmptyResponse>(null, error));
            });
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabAdminAPI.DeleteTask"/>
        public static Task<PlayFabCommonResponse<EmptyResponse>> DeleteTaskAsync(DeleteTaskRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<EmptyResponse>>();
            PlayFabAdminAPI.DeleteTask(request, (result) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<EmptyResponse>(result, null));
            }, (error) =>
            {
                taskCompletionSource.SetResult(new PlayFabCommonResponse<EmptyResponse>(null, error));
            });
            return taskCompletionSource.Task;
        }
#endif
    }
}
