import Container from '@mui/material/Container';
import { useState } from 'react';
import Header from '@/components/Header';
import CustomTable, { type CellData, type PagingData } from "@/components/CustomTable";
import { useNavigate } from "react-router-dom";

import type { Media, Show } from '../types';
import { useQuery } from '@tanstack/react-query';
import { mediaQuerySearchOptions } from '../api/queryOptions';

import { useSearchParams } from 'react-router';

const MediaPage = () => {
    const [searchParams, setSearchParams] = useSearchParams({ page: '1', library: '' });

    const [search, setSearch] = useState('');
    const [pageSize] = useState(18);
        
    const navigate = useNavigate();

    const libraryId = Number(searchParams.get('library')) || undefined;
    const pageNumber = Number(searchParams.get('page')) || 1;

    const { data: media, refetch: refetchMedia, isLoading } = useQuery(mediaQuerySearchOptions(search, pageNumber, pageSize, libraryId));

    const handleRetry = () => {
        refetchMedia();
    };

    const Search = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
        setSearch(e.target.value);
    }
    
    const HandlePageIndexChange = (_: React.ChangeEvent<unknown>, value: number) => {
        setSearchParams({ page: value.toString(), library: searchParams.get('library') ?? '' });
    }

    const paging = {
        currentPage: pageNumber,
        dataTotal: media?.dataCount,
        pageSize: pageSize,
        changePage: HandlePageIndexChange
     } as PagingData;   

    const columns = [
        { key: 'title', name: 'ID', align: 'left' },
        { key: 'mediaType', name: 'Type', align: 'center' },
        { key: 'duration', name: 'Duration', align: 'right', format: (duration: number) => (duration /1000/ 60).toFixed(5) + ' (M)' },
        { key: 'width', name: 'Width', align: 'right', format: (width: string) => width + " px" },
        { key: 'height', name: 'Height', align: 'right', format: (height: string) => height + " px" },
        { key: 'show', name: 'Show', align: 'center', format: (show: Show) => (show?.name)},
        { key: 'episodeNumber', name: 'Episode', align: 'center' },
        { key: 'seasonNumber', name: 'Season', align: 'center' },
    ] as CellData<Media>[];

    const actionItems = [
        { key: 'a1', name: "Tags", align: 'center', action: (e) => navigate("/queue/" + e.id), icon: "Tag"  }
    ] as CellData<Media>[];

    return (
        <Container disableGutters maxWidth={false}>
            <Header Title="Media">
            </Header>
            <CustomTable data={media?.data} columns={columns} handleRetry={handleRetry} isLoading={isLoading} searchFN={Search} paging={paging} actionColumns={actionItems}/>
         </Container>
    )
}

export default MediaPage;