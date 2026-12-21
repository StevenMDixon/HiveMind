import Container from '@mui/material/Container';
import { useNavigate } from "react-router-dom";
import { useSearchParams } from 'react-router';
import { useState } from 'react';
import Header from '@/components/Header';
import CustomTable, { type CellData, type PagingData } from '@/components/CustomTable';

import type { Library } from '../types';

import { libraryQuerySearchOptions, libraryTypesQueryOptions } from '../api/queryOptions';
import { useQuery, useQueryClient } from '@tanstack/react-query';

import LibraryCreateDialog from '../components/LibraryCreateDialog';
import { useLibraryCreateHook, useLibraryDeleteHook, useLibraryRefreshHook } from '../hooks/libraryHooks';
import { importKeys } from '@/providers/importKeys';
import { getImportStatus } from '../api/requests';
import { Box, Typography } from '@mui/material';
import { RandomMediaByTypeOptions } from '@/api/queryOptions';

const LibraryPage = () => {
    const { data } = useQuery({
        queryKey: importKeys.status,
        queryFn: getImportStatus,
    });

    const [searchParams, setSearchParams] = useSearchParams({ page: '1' });

    const [search, setSearch] = useState('');
    const [pageSize] = useState(18);

    const pageNumber = Number(searchParams.get('page')) || 1;

    const { data: libraries, refetch: refetchLibraries, isLoading } = useQuery(libraryQuerySearchOptions(search, pageNumber, pageSize));
    const { data: libraryTypes } = useQuery(libraryTypesQueryOptions());

    const navigate = useNavigate();

    const { mutate: createLibrary } = useLibraryCreateHook();
    const { mutate: deleteLibrary } = useLibraryDeleteHook();
    const { mutate: refreshLibrary } = useLibraryRefreshHook()
    
    const handleCreateLibrary = async (libraryInputs : Library)  => {
        createLibrary(libraryInputs);
    };

    const handleDeleteLibrary = async (libraryId: number) => {
        deleteLibrary(libraryId)
    };

    const handleRefreshLibrary = async (libraryId: number) => {
        refreshLibrary(libraryId)
    }

    const queryClient = useQueryClient(); // Access the cache client


    const navigateToRandomMedia = async  (libraryId: number) => {

        try {
            const data = await queryClient.fetchQuery(RandomMediaByTypeOptions("", libraryId.toString()));
            
            let url = '/queue/' + data;
            
            if (libraryId) {
                url += (url.includes('?') ? '&' : '?') + 'library=' + libraryId;
            }

            navigate(url);
        } catch (error) {
            console.error('Fetch failed:', error);
        }
    }

    const columns = [
        { key: 'id', name: 'ID', align: 'left' },
        { key: 'name', name: 'Name', align: 'left' },
        { key: 'type', name: 'Type', align: 'left' },
        { key: 'path', name: 'Path', align: 'left' }
    ] as CellData<Library>[];

    const actionColumns = [
        { key: 'a5', name: "Tag", align: 'center', action: (e) => navigateToRandomMedia(e.id), icon: "Tag",  disabled: (e: Library) => !e.isProcessed},
        { key: 'a4', name: "View", align: 'center', action: (e) => navigate("/media?library=" + e.id), icon: "View",  disabled: (e: Library) => !e.isProcessed},
        { key: 'a1', name: "Edit", align: 'center', action: (e) => navigate("/libraries/" + e.id), icon: "Edit"  },
        { key: 'a2', name: "Delete", align: 'center', action: (e) => handleDeleteLibrary(e.id), icon: "Delete" },
        { key: 'a3', name: "Refresh", align: 'center', action: (e) => handleRefreshLibrary(e.id), icon: "Refresh",  disabled: (e: Library) => !e.isProcessed},
    ] as CellData<Library>[];

    const handleRetry = () => {
        refetchLibraries();
    };

    const Search = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
        setSearch(e.target.value);
    }
    
    const HandlePageIndexChange = (_: React.ChangeEvent<unknown>, value: number) => {
        setSearchParams({ page: value.toString() });
    }

    const paging = {
        currentPage: pageNumber,
        dataTotal: libraries?.dataCount,
        pageSize: pageSize,
        changePage: HandlePageIndexChange
     } as PagingData;   

    return (
        <Container disableGutters maxWidth={false}>
            <Header Title="Libraries">
                {libraryTypes && <LibraryCreateDialog createLibrary={handleCreateLibrary} libraryTypes={libraryTypes} />}
            </Header>
            <Box sx={{width: '80%', border: 1, borderColor: 'secondary.main', color: 'secondary.main', padding: '5px;', textAlign: 'center', borderRadius: '5px', margin: '10px auto'}}>
                <Typography>Importer Status: {data?.message ?? "No import activity"}</Typography>
            </Box>
            <CustomTable data={libraries?.data} columns={columns} actionColumns={actionColumns} handleRetry={handleRetry} isLoading={isLoading} searchFN={Search} paging={paging}></CustomTable>
        </Container>
    )
}

export default LibraryPage;