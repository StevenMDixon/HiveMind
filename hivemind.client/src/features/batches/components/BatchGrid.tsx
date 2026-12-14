
import { useQuery } from '@tanstack/react-query';
import { batchQueryOptions } from '../api/queryOptions';
import CustomTable, { type CellData, type PagingData } from "@/components/CustomTable";
import type { Batches } from '../types';
import { useSearchParams } from 'react-router-dom';
import { useState } from 'react';
import Box from '@mui/material/Box';

const BatchGrid = () => {
    const [pageSize] = useState(18);
    const [searchParams, setSearchParams] = useSearchParams({ page: '1' });

    const pageNumber = Number(searchParams.get('page')) || 1;

    const {data: batches, refetch: refetchBatches, isLoading } = useQuery(batchQueryOptions(pageNumber, pageSize));

    const testcolumns = [
            { key: 'id', name: 'Id', align: 'left' },
            { key: 'programStrategyId', name: 'Program Strategy', align: 'left' },
            { key: 'startDate', name: 'Start Date', align: 'left' },
            { key: 'endDate', name: 'End Date', align: 'left' },
            { key: 'status', name: 'Status', align: 'left' }
    ] as CellData<Batches>[];

    const handleRetry = () => refetchBatches();

    const HandlePageIndexChange = (_: React.ChangeEvent<unknown>, value: number) => {
        setSearchParams({ page: value.toString() });
    }

    const paging = {
        currentPage: pageNumber,
        dataTotal: batches?.dataCount,
        pageSize: pageSize,
        changePage: HandlePageIndexChange
    } as PagingData;   
    
    return (
        <Box>
            <CustomTable
                data={batches?.data ?? []}
                columns={testcolumns}
                handleRetry={handleRetry}
                isLoading={isLoading}   
                paging={paging} 
            >   
            </CustomTable>
        </Box>
    );
}

export default BatchGrid;