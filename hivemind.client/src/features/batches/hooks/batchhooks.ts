import { useMutation, useQueryClient } from '@tanstack/react-query';
import { createBatch } from '../api/requests';
import { useGlobalNotification } from '@/Dashboard/useGlobalNotification';
import { batchKeys } from '../api/queryKeys';

export const useBatchCreateHook = () => {
    const queryClient = useQueryClient();
    const { showNotification } = useGlobalNotification();

    return useMutation({
        mutationFn: createBatch,
        onSuccess: () => {
            showNotification("Batch created", "success");
            queryClient.invalidateQueries({ queryKey: batchKeys.all });
        },
        onError: () => {
            showNotification("Failed to create batch", "error");
        },
    });
};
