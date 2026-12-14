
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { resultQueryOptions } from '../api/queryOptions';
import CustomTable, { type CellData, type PagingData } from "@/components/CustomTable";
import type { BatchResults } from '../types';
import { useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import ResultsPreviewDialog from './ResultsPreviewDialog';
import { getResultsJson } from '../api/requests';

const ResultGrid = () => {
    const [pageSize] = useState(18);
    const [searchParams, setSearchParams] = useSearchParams({ page: '1' });

    const pageNumber = Number(searchParams.get('page')) || 1;

    const {data: results, refetch: refetchBatches, isLoading } = useQuery(resultQueryOptions(pageNumber, pageSize));
    
    const [previewOpen, setPreviewOpen] = useState(false);

    const [selectedResult, setSelectedResult] = useState<BatchResults | null>(null);

    const queryClient = useQueryClient(); // Access the cache client

    const handleViewResults = async (id: number) => {
        try {
            const data = await queryClient.fetchQuery({
                queryKey: ['Result', id],
                queryFn: () => getResultsJson(id),
                staleTime: 0,
            });
            console.log(data)
            return data;
        } catch (error) {
            console.error('Fetch failed:', error);
            return null;
        }
    }

    const handlePreviewOpen = async (result: BatchResults) => {
        const data = await handleViewResults(result.id);
        
        setSelectedResult(data);
        setPreviewOpen(true);
    };

    const testcolumns = [
            { key: 'id', name: 'Id', align: 'left' },
            { key: 'programStrategyId', name: 'Program Strategy', align: 'left' },
            { key: 'date', name: 'Date', align: 'left' },
            { key: 'filePath', name: 'File Path', align: 'left' }
    ] as CellData<BatchResults>[];

    const actionColumns = [
            { key: 'a1', name: "Refresh", align: 'center', action: (e) => handlePreviewOpen(e), icon: "View"  },
    ] as CellData<BatchResults>[]

    const handleRetry = () => refetchBatches();

    const HandlePageIndexChange = (_: React.ChangeEvent<unknown>, value: number) => {
        setSearchParams({ page: value.toString() });
    }
    
    const paging = {
        currentPage: pageNumber,
        dataTotal: results?.dataCount,
        pageSize: pageSize,
        changePage: HandlePageIndexChange
    } as PagingData;   
    
    return (
        <div>
            <CustomTable
                data={results?.data ?? []}
                columns={testcolumns}
                handleRetry={handleRetry}
                isLoading={isLoading}   
                paging={paging}
                actionColumns={actionColumns}
                
            >   
            </CustomTable>
            <ResultsPreviewDialog
                open={previewOpen}
                onClose={() => setPreviewOpen(false)}
                jsonData={JSON.stringify(selectedResult)}
            />
        </div>
    );
}

export default ResultGrid;